using NXAI.SupplyChain.Application.Coordination;
using NXAI.SupplyChain.Application.Contracts.Dtos.PurchaseOrder;
using NXAI.SupplyChain.Application.Contracts.Interfaces;
using NXAI.SupplyChain.Application.Mappers;
using NXAI.SupplyChain.Domain.Aggregates;
using NXAI.SupplyChain.Domain.Exceptions;
using NXAI.SupplyChain.Domain.Ports;
using NXAI.SupplyChain.Domain.Queries;
using NXAI.SupplyChain.Domain.Repositories;

namespace NXAI.SupplyChain.Application.Services;

/// <summary>
/// Application：Reader 校验 → Aggregate 行为 → Repository 加载/落库。
/// </summary>
public sealed class PurchaseOrderService(
    IPurchaseOrderRepository purchaseOrderRepository,
    IPurchaseOrderQuery purchaseOrderQuery,
    IPurchaseOrderNumberAllocator numberAllocator,
    SupplyChainReferenceCoordinator referenceCoordinator,
    ISupplierReader supplierReader) : AbstractAppService, IPurchaseOrderService
{
    /// <inheritdoc />
    public async Task<ServiceResult<IdDto>> CreateAsync(PurchaseOrderCreationDto input) =>
        await CreateInternalAsync(PurchaseOrderCommandMapper.ToCreationCommand(input));

    /// <inheritdoc />
    public async Task<ServiceResult<IdDto>> CreateMaterialPurchaseAsync(MaterialPurchaseOrderCreationDto input) =>
        await CreateInternalAsync(PurchaseOrderCommandMapper.ToCreationCommand(input));

    /// <inheritdoc />
    public async Task<ServiceResult<IdDto>> CreateProductPurchaseAsync(ProductPurchaseOrderCreationDto input) =>
        await CreateInternalAsync(PurchaseOrderCommandMapper.ToCreationCommand(input));

    /// <inheritdoc />
    public async Task<ServiceResult<IdDto>> AddLineAsync(long purchaseOrderId, PurchaseOrderLineCreationDto input)
    {
        input.TrimStringFields();

        try
        {
            var lineCommand = PurchaseOrderCommandMapper.ToLineCommand(input);
            if (lineCommand.LineType == PurchaseOrderLine.LineTypeMaterial)
            {
                await referenceCoordinator.ValidatePurchaseOrderLineMaterialAsync(
                    lineCommand.MaterialId!.Value,
                    lineCommand.UomId);
            }
            else
            {
                await referenceCoordinator.ValidatePurchaseOrderLineProductAsync(
                    lineCommand.ProductId!.Value,
                    lineCommand.UomId);
            }

            var order = await GetOrderForWriteAsync(purchaseOrderId);
            var line = order.AddLine(lineCommand);
            await purchaseOrderRepository.UpdateAsync(order);
            return new IdDto(line.Id);
        }
        catch (PurchaseOrderNotFoundException ex)
        {
            return Problem(HttpStatusCode.NotFound, ex.Message);
        }
        catch (PurchaseOrderDomainException ex)
        {
            return Problem(HttpStatusCode.BadRequest, ex.Message);
        }
    }

    /// <inheritdoc />
    public async Task<ServiceResult> RemoveLineAsync(long purchaseOrderId, long lineId)
    {
        try
        {
            var order = await GetOrderForWriteAsync(purchaseOrderId);
            order.RemoveLine(lineId);
            await purchaseOrderRepository.UpdateAsync(order);
            return ServiceResult();
        }
        catch (PurchaseOrderNotFoundException ex)
        {
            return Problem(HttpStatusCode.NotFound, ex.Message);
        }
        catch (PurchaseOrderDomainException ex)
        {
            return Problem(HttpStatusCode.BadRequest, ex.Message);
        }
    }

    /// <inheritdoc />
    public async Task<ServiceResult> ConfirmAsync(long purchaseOrderId)
    {
        try
        {
            var order = await GetOrderForWriteAsync(purchaseOrderId);
            order.Confirm();
            await purchaseOrderRepository.UpdateAsync(order);
            return ServiceResult();
        }
        catch (PurchaseOrderNotFoundException ex)
        {
            return Problem(HttpStatusCode.NotFound, ex.Message);
        }
        catch (PurchaseOrderDomainException ex)
        {
            return Problem(HttpStatusCode.BadRequest, ex.Message);
        }
    }

    /// <inheritdoc />
    public async Task<ServiceResult> CancelAsync(long purchaseOrderId)
    {
        try
        {
            var order = await GetOrderForWriteAsync(purchaseOrderId);
            order.Cancel();
            await purchaseOrderRepository.UpdateAsync(order);
            return ServiceResult();
        }
        catch (PurchaseOrderNotFoundException ex)
        {
            return Problem(HttpStatusCode.NotFound, ex.Message);
        }
        catch (PurchaseOrderDomainException ex)
        {
            return Problem(HttpStatusCode.BadRequest, ex.Message);
        }
    }

    /// <inheritdoc />
    public async Task<PageModelDto<PurchaseOrderDto>> GetPagedAsync(PurchaseOrderSearchDto input)
    {
        input.TrimStringFields();
        var result = await purchaseOrderQuery.SearchAsync(new PurchaseOrderSearchCriteria
        {
            Status = input.Status,
            SupplierId = input.SupplierId,
            Keywords = input.Keywords,
            Skip = input.SkipRows(),
            Take = input.PageSize,
        });

        if (result.Total == 0)
        {
            return new PageModelDto<PurchaseOrderDto>(input);
        }

        var dtos = Mapper.Map<List<PurchaseOrderDto>>(result.Items);
        return new PageModelDto<PurchaseOrderDto>(input, dtos, result.Total);
    }

    /// <inheritdoc />
    public async Task<PurchaseOrderDto?> GetAsync(long purchaseOrderId)
    {
        var entity = await purchaseOrderRepository.GetWithLinesAsync(purchaseOrderId);
        if (entity is null)
        {
            return null;
        }

        var dto = Mapper.Map<PurchaseOrderDto>(entity);
        dto.Lines = entity.Lines
            .Where(x => !x.IsDeleted)
            .OrderBy(x => x.LineNo)
            .Select(Mapper.Map<PurchaseOrderLineDto>)
            .ToList();
        return dto;
    }

    /// <inheritdoc />
    public async Task<PurchasePriceCompareResultDto> ComparePricesAsync(PurchasePriceCompareQueryDto input)
    {
        input ??= new PurchasePriceCompareQueryDto();
        var result = new PurchasePriceCompareResultDto
        {
            MaterialId = input.MaterialId,
            ProductId = input.ProductId
        };

        if (!input.MaterialId.HasValue && !input.ProductId.HasValue)
        {
            return result;
        }

        var rows = await purchaseOrderQuery.ListPriceHistoryAsync(
            input.MaterialId,
            input.ProductId,
            input.Top <= 0 ? 30 : input.Top);

        if (rows.Count == 0)
        {
            return result;
        }

        var suppliers = await supplierReader.GetManyAsync(rows.Select(x => x.SupplierId));
        result.Items = rows.Select(r =>
        {
            suppliers.TryGetValue(r.SupplierId, out var s);
            return new PurchasePriceCompareItemDto
            {
                PurchaseOrderId = r.PurchaseOrderId,
                OrderNo = r.OrderNo,
                SupplierId = r.SupplierId,
                SupplierCode = s?.Code ?? string.Empty,
                SupplierName = s?.Name ?? string.Empty,
                OrderDate = r.OrderDate,
                Status = r.Status,
                LineType = r.LineType,
                MaterialId = r.MaterialId,
                ProductId = r.ProductId,
                Qty = r.Qty,
                UnitPrice = r.UnitPrice
            };
        }).ToList();

        result.BySupplier = result.Items
            .GroupBy(x => x.SupplierId)
            .Select(g =>
            {
                var priced = g.Where(x => x.UnitPrice.HasValue).ToList();
                var last = g.OrderByDescending(x => x.OrderDate).First();
                return new PurchasePriceCompareSupplierSummaryDto
                {
                    SupplierId = g.Key,
                    SupplierCode = last.SupplierCode,
                    SupplierName = last.SupplierName,
                    SampleCount = priced.Count,
                    MinUnitPrice = priced.Count == 0 ? null : priced.Min(x => x.UnitPrice),
                    MaxUnitPrice = priced.Count == 0 ? null : priced.Max(x => x.UnitPrice),
                    AvgUnitPrice = priced.Count == 0
                        ? null
                        : Math.Round(priced.Average(x => x.UnitPrice!.Value), 4),
                    LastUnitPrice = last.UnitPrice,
                    LastOrderDate = last.OrderDate
                };
            })
            .OrderBy(x => x.MinUnitPrice ?? decimal.MaxValue)
            .ThenBy(x => x.SupplierName)
            .ToList();

        return result;
    }

    private async Task<PurchaseOrder> GetOrderForWriteAsync(long purchaseOrderId) =>
        await purchaseOrderRepository.GetForWriteWithLinesAsync(purchaseOrderId)
        ?? throw new PurchaseOrderNotFoundException();

    private async Task<ServiceResult<IdDto>> CreateInternalAsync(Domain.Models.PurchaseOrderCreationCommand command)
    {
        try
        {
            if (!string.IsNullOrWhiteSpace(command.IdempotencyKey))
            {
                var existing = await purchaseOrderRepository.FindByIdempotencyKeyAsync(command.IdempotencyKey);
                if (existing is not null)
                {
                    return new IdDto(existing.Id);
                }
            }

            await referenceCoordinator.ValidatePurchaseOrderCreateAsync(command);
            var orderNo = await numberAllocator.AllocateAsync(DateTime.Now);
            var order = PurchaseOrder.Create(command, orderNo.Value);
            await purchaseOrderRepository.InsertAsync(order);
            return new IdDto(order.Id);
        }
        catch (PurchaseOrderNotFoundException ex)
        {
            return Problem(HttpStatusCode.NotFound, ex.Message);
        }
        catch (PurchaseOrderDomainException ex)
        {
            return Problem(HttpStatusCode.BadRequest, ex.Message);
        }
    }
}
