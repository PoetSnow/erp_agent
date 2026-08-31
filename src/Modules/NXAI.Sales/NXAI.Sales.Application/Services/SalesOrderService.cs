using NXAI.Sales.Application.Coordination;
using NXAI.Sales.Application.Mappers;
using NXAI.Sales.Domain.Aggregates;
using NXAI.Sales.Domain.Exceptions;
using NXAI.Sales.Domain.Ports;
using NXAI.Sales.Domain.Queries;
using NXAI.Sales.Domain.Repositories;

namespace NXAI.Sales.Application.Services;

public sealed class SalesOrderService(
    ISalesOrderRepository salesOrderRepository,
    ISalesOrderQuery salesOrderQuery,
    ISalesOrderNumberAllocator numberAllocator,
    SalesReferenceCoordinator referenceCoordinator) : AbstractAppService, ISalesOrderService
{
    /// <inheritdoc />
    public async Task<ServiceResult<IdDto>> CreateAsync(SalesOrderCreationDto input)
    {
        input.TrimStringFields();
        try
        {
            if (!string.IsNullOrWhiteSpace(input.IdempotencyKey))
            {
                var existing = await salesOrderRepository.FindByIdempotencyKeyAsync(input.IdempotencyKey.Trim());
                if (existing is not null)
                {
                    return new IdDto(existing.Id);
                }
            }

            var command = SalesOrderCommandMapper.ToCommand(input);
            await referenceCoordinator.ValidateDraftHeaderAsync(command.ServiceRegionId, command.CustomerId);
            command.ResolvedKits = await referenceCoordinator.ResolveKitsAsync(command.Kits);

            var orderNo = await numberAllocator.AllocateAsync(command.OrderDate ?? DateTime.Now);
            var entity = SalesOrder.Create(command, orderNo.Value);
            await salesOrderRepository.InsertAsync(entity);
            return new IdDto(entity.Id);
        }
        catch (SalesOrderDomainException ex)
        {
            return Problem(HttpStatusCode.BadRequest, ex.Message);
        }
    }

    /// <inheritdoc />
    public async Task<ServiceResult> UpdateAsync(long salesOrderId, SalesOrderUpdationDto input)
    {
        input.TrimStringFields();
        try
        {
            var salesOrder = await salesOrderRepository.GetForWriteWithLinesAndKitsAsync(salesOrderId)
                ?? throw new SalesOrderNotFoundException();

            if (salesOrder.Status == SalesOrder.StatusCompleted)
            {
                throw new SalesOrderDomainException("已完成的销售单不可修改");
            }

            var command = SalesOrderCommandMapper.ToUpdateCommand(input);
            if (salesOrder.Status == SalesOrder.StatusDraft)
            {
                await referenceCoordinator.ValidateDraftHeaderAsync(command.ServiceRegionId, command.CustomerId);
                command.ResolvedKits = await referenceCoordinator.ResolveKitsAsync(command.Kits);
                salesOrder.UpdateDraft(command);
            }
            else
            {
                await referenceCoordinator.EnsureNoActiveOutboundAsync(salesOrderId);
                salesOrder.UpdateConfirmed(command);
            }

            await salesOrderRepository.UpdateAsync(salesOrder);
            return ServiceResult();
        }
        catch (SalesOrderNotFoundException ex)
        {
            return Problem(HttpStatusCode.NotFound, ex.Message);
        }
        catch (SalesOrderDomainException ex)
        {
            return Problem(HttpStatusCode.BadRequest, ex.Message);
        }
    }

    /// <inheritdoc />
    public async Task<ServiceResult> ConfirmAsync(long salesOrderId)
    {
        try
        {
            var salesOrder = await salesOrderRepository.GetForWriteWithLinesAsync(salesOrderId)
                ?? throw new SalesOrderNotFoundException();

            salesOrder.Confirm();
            await salesOrderRepository.UpdateAsync(salesOrder);
            return ServiceResult();
        }
        catch (SalesOrderNotFoundException ex)
        {
            return Problem(HttpStatusCode.NotFound, ex.Message);
        }
        catch (SalesOrderDomainException ex)
        {
            return Problem(HttpStatusCode.BadRequest, ex.Message);
        }
    }

    /// <inheritdoc />
    public async Task<PageModelDto<SalesOrderDto>> GetPagedAsync(SalesOrderSearchDto input)
    {
        input.TrimStringFields();
        var result = await salesOrderQuery.SearchAsync(new SalesOrderSearchCriteria
        {
            Status = input.Status,
            Skip = input.SkipRows(),
            Take = input.PageSize,
        });

        if (result.Total == 0)
        {
            return new PageModelDto<SalesOrderDto>(input);
        }

        return new PageModelDto<SalesOrderDto>(input, result.Items.Select(Map).ToList(), result.Total);
    }

    /// <inheritdoc />
    public async Task<SalesOrderDto?> GetAsync(long salesOrderId)
    {
        var entity = await salesOrderRepository.GetWithLinesAndKitsAsync(salesOrderId);
        return entity is null ? null : Map(entity);
    }

    private static SalesOrderDto Map(SalesOrder entity) => new()
    {
        Id = entity.Id,
        OrderNo = entity.OrderNo,
        ServiceRegionId = entity.ServiceRegionId,
        CustomerId = entity.CustomerId,
        OrderDate = entity.OrderDate,
        Status = entity.Status,
        ChannelType = entity.ChannelType,
        ChannelSource = entity.ChannelSource,
        ExternalOrderNo = entity.ExternalOrderNo,
        DeliveryMode = entity.DeliveryMode,
        ConsigneeName = entity.ConsigneeName,
        ConsigneeMobile = entity.ConsigneeMobile,
        ConsigneeRegionCode = entity.ConsigneeRegionCode,
        ConsigneeAddress = entity.ConsigneeAddress,
        Currency = entity.Currency,
        TotalAmount = entity.TotalAmount,
        Remark = entity.Remark,
        Kits = entity.Kits.Where(x => !x.IsDeleted).OrderBy(x => x.KitLineNo).Select(x => new SalesOrderKitDto
        {
            Id = x.Id,
            KitLineNo = x.KitLineNo,
            SalesKitBomId = x.SalesKitBomId,
            KitQty = x.KitQty,
            SalesKitBomCode = x.SalesKitBomCode,
            SalesKitBomName = x.SalesKitBomName,
            SalesKitBomVersion = x.SalesKitBomVersion,
        }).ToList(),
        Lines = entity.Lines.Where(x => !x.IsDeleted).OrderBy(x => x.LineNo).Select(x => new SalesOrderLineDto
        {
            Id = x.Id,
            SalesOrderKitId = x.SalesOrderKitId,
            BomLineId = x.BomLineId,
            LineNo = x.LineNo,
            ProductId = x.ProductId,
            ProductCode = x.ProductCode,
            ProductName = x.ProductName,
            Qty = x.Qty,
            UomId = x.UomId,
            UomSymbol = x.UomSymbol,
            UomName = x.UomName,
            UnitPrice = x.UnitPrice,
            LineAmount = x.LineAmount,
            ShippedQty = x.ShippedQty,
            Remark = x.Remark,
        }).ToList(),
    };
}
