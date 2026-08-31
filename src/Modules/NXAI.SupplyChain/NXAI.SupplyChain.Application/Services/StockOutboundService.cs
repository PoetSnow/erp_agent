using NXAI.SupplyChain.Application.Coordination;
using NXAI.SupplyChain.Application.Contracts.Dtos.StockOutbound;
using NXAI.SupplyChain.Application.Contracts.Interfaces;
using NXAI.SupplyChain.Application.Mappers;
using NXAI.SupplyChain.Domain.Aggregates;
using NXAI.SupplyChain.Domain.Exceptions;
using NXAI.SupplyChain.Domain.Ports;
using NXAI.SupplyChain.Domain.Queries;
using NXAI.SupplyChain.Domain.Repositories;

namespace NXAI.SupplyChain.Application.Services;

public sealed class StockOutboundService(
    IStockOutboundRepository stockOutboundRepository,
    IStockOutboundQuery stockOutboundQuery,
    IStockOutboundNumberAllocator numberAllocator,
    InventoryReferenceCoordinator inventoryCoordinator,
    SupplyChainReferenceCoordinator referenceCoordinator,
    StockOutboundCoordinator stockOutboundCoordinator,
    ISalesFulfillmentReader salesFulfillmentReader) : AbstractAppService, IStockOutboundService
{
    /// <inheritdoc />
    public async Task<ServiceResult<IdDto>> CreateSalesOutboundAsync(SalesOutboundCreationDto input)
    {
        input.TrimStringFields();
        try
        {
            var command = ReturnAndSalesCommandMapper.ToCommand(input);
            await referenceCoordinator.ValidateWarehouseAsync(command.WarehouseId);
            command.SalesOrder = await referenceCoordinator.GetSalesOrderForOutboundRequiredAsync(command.SalesOrderId);

            var productIds = command.Lines.Select(x => x.ProductId).Distinct().ToList();
            command.ProductLabels = productIds.Count == 0
                ? new Dictionary<long, Domain.Models.ProductRef>()
                : await referenceCoordinator.GetProductLabelsAsync(productIds);

            foreach (var line in command.Lines)
            {
                if (line.ProductSerialNos.Count == 0)
                {
                    continue;
                }

                await inventoryCoordinator.ValidateProductSerialsForOutboundAsync(
                    command.WarehouseId,
                    line.ProductId,
                    line.ProductSerialNos);
            }

            var serialKeys = command.Lines
                .SelectMany(line => line.ProductSerialNos.Select(sn => (line.ProductId, SerialNo: sn.Trim())))
                .Distinct()
                .ToList();
            await stockOutboundRepository.PrepareProductSerialsForSalesOutboundAsync(serialKeys);

            var serialIds = await inventoryCoordinator.ResolveProductSerialIdsAsync(command);
            var outboundDate = command.OutboundDate ?? DateTime.Now;
            var outboundNo = await numberAllocator.AllocateAsync(outboundDate);
            var entity = StockOutbound.CreateSales(command, outboundNo.Value, serialIds);
            await stockOutboundRepository.InsertAsync(entity);

            return new IdDto(entity.Id);
        }
        catch (StockOutboundDomainException ex)
        {
            return Problem(HttpStatusCode.BadRequest, ex.Message);
        }
        catch (InventorySerialDomainException ex)
        {
            return Problem(HttpStatusCode.BadRequest, ex.Message);
        }
    }

    /// <inheritdoc />
    public async Task<ServiceResult> PostAsync(long stockOutboundId)
    {
        try
        {
            var outbound = await stockOutboundRepository.GetForWriteWithLinesAsync(stockOutboundId)
                ?? throw new StockOutboundNotFoundException();

            var serials = await stockOutboundRepository.GetSerialsByOutboundIdAsync(stockOutboundId);
            var plan = outbound.Post(serials);
            await inventoryCoordinator.ApplyOutboundPostPlanAsync(plan);
            await stockOutboundRepository.UpdateAsync(outbound);
            await stockOutboundCoordinator.RecordShipmentsAsync(outbound);
            await stockOutboundCoordinator.SyncDevicesAfterSalesPostAsync(
                outbound,
                stockOutboundId,
                serials.Select(x => x.SerialNo).Where(x => !string.IsNullOrWhiteSpace(x)).Distinct(StringComparer.OrdinalIgnoreCase).ToList());

            return ServiceResult();
        }
        catch (StockOutboundNotFoundException ex)
        {
            return Problem(HttpStatusCode.NotFound, ex.Message);
        }
        catch (StockOutboundDomainException ex)
        {
            return Problem(HttpStatusCode.BadRequest, ex.Message);
        }
        catch (InventorySerialDomainException ex)
        {
            return Problem(HttpStatusCode.BadRequest, ex.Message);
        }
        catch (InventoryDomainException ex)
        {
            return Problem(HttpStatusCode.BadRequest, ex.Message);
        }
    }

    /// <inheritdoc />
    public async Task<ServiceResult> VoidAsync(long stockOutboundId)
    {
        try
        {
            var outbound = await stockOutboundRepository.GetForWriteAsync(stockOutboundId)
                ?? throw new StockOutboundNotFoundException();

            outbound.Void();
            await stockOutboundRepository.DeleteSerialsByOutboundIdAsync(stockOutboundId);
            await stockOutboundRepository.UpdateAsync(outbound);
            return ServiceResult();
        }
        catch (StockOutboundNotFoundException ex)
        {
            return Problem(HttpStatusCode.NotFound, ex.Message);
        }
        catch (StockOutboundDomainException ex)
        {
            return Problem(HttpStatusCode.BadRequest, ex.Message);
        }
    }

    /// <inheritdoc />
    public async Task<PageModelDto<StockOutboundDto>> GetPagedAsync(StockOutboundSearchDto input)
    {
        input.TrimStringFields();
        var result = await stockOutboundQuery.SearchAsync(new StockOutboundSearchCriteria
        {
            Status = input.Status,
            SalesOrderId = input.SalesOrderId,
            Skip = input.SkipRows(),
            Take = input.PageSize,
        });

        if (result.Total == 0)
        {
            return new PageModelDto<StockOutboundDto>(input);
        }

        return new PageModelDto<StockOutboundDto>(input, result.Items.Select(Map).ToList(), result.Total);
    }

    /// <inheritdoc />
    public async Task<StockOutboundFulfillmentDto?> GetFulfillmentAsync(long salesOrderId)
    {
        var snapshot = await salesFulfillmentReader.GetForFulfillmentAsync(salesOrderId);
        if (snapshot is null)
        {
            return null;
        }

        return new StockOutboundFulfillmentDto
        {
            SalesOrderId = snapshot.Id,
            CustomerId = snapshot.CustomerId,
            SalesOrderNo = snapshot.OrderNo,
            DeliveryMode = snapshot.DeliveryMode,
            ConsigneeName = snapshot.ConsigneeName,
            ConsigneeMobile = snapshot.ConsigneeMobile,
            ConsigneeAddress = snapshot.ConsigneeAddress,
            Lines = snapshot.Lines
                .Select(x => new StockOutboundFulfillmentLineDto
                {
                    SalesOrderLineId = x.Id,
                    SalesOrderKitId = x.SalesOrderKitId,
                    SalesKitBomCode = x.SalesKitBomCode,
                    SalesKitBomName = x.SalesKitBomName,
                    KitQty = x.KitQty,
                    ProductId = x.ProductId,
                    ProductCode = x.ProductCode,
                    ProductName = x.ProductName,
                    Qty = x.Qty,
                    ShippedQty = x.ShippedQty,
                    UomId = x.UomId,
                    UomSymbol = x.UomSymbol,
                    IsSerialManaged = x.IsSerialManaged,
                })
                .ToList(),
        };
    }

    /// <inheritdoc />
    public async Task<StockOutboundDto?> GetAsync(long stockOutboundId)
    {
        var entity = await stockOutboundRepository.GetWithLinesAsync(stockOutboundId);
        if (entity is null)
        {
            return null;
        }

        var serials = await stockOutboundRepository.GetSerialsByOutboundIdAsync(stockOutboundId);
        return Map(entity, serials.ToList());
    }

    private static StockOutboundDto Map(StockOutbound entity) => Map(entity, []);

    private static StockOutboundDto Map(StockOutbound entity, List<Domain.Entities.StockOutboundSerial> serials) => new()
    {
        Id = entity.Id,
        OutboundNo = entity.OutboundNo,
        OutboundType = entity.OutboundType,
        Status = entity.Status,
        WarehouseId = entity.WarehouseId,
        SalesOrderId = entity.SalesOrderId,
        CustomerId = entity.CustomerId,
        SalesOrderNo = entity.SalesOrderNo,
        ChannelType = entity.ChannelType,
        ChannelSource = entity.ChannelSource,
        ExternalOrderNo = entity.ExternalOrderNo,
        DeliveryMode = entity.DeliveryMode,
        ConsigneeName = entity.ConsigneeName,
        ConsigneeMobile = entity.ConsigneeMobile,
        ConsigneeRegionCode = entity.ConsigneeRegionCode,
        ConsigneeAddress = entity.ConsigneeAddress,
        OutboundDate = entity.OutboundDate,
        PostedTime = entity.PostedTime,
        Remark = entity.Remark,
        Lines = entity.Lines.Where(x => !x.IsDeleted).OrderBy(x => x.LineNo).Select(x => new StockOutboundLineDto
        {
            Id = x.Id,
            LineNo = x.LineNo,
            SalesOrderLineId = x.SalesOrderLineId,
            SalesOrderKitId = x.SalesOrderKitId,
            SalesKitBomCode = x.SalesKitBomCode,
            SalesKitBomName = x.SalesKitBomName,
            KitQty = x.KitQty,
            ProductId = x.ProductId,
            ProductCode = x.ProductCode,
            ProductName = x.ProductName,
            Qty = x.Qty,
            UomId = x.UomId,
            UomSymbol = x.UomSymbol,
            IsSerialManaged = x.IsSerialManaged,
            ProductSerialNos = serials
                .Where(s => s.StockOutboundLineId == x.Id)
                .Select(s => s.SerialNo)
                .ToList(),
            Remark = x.Remark,
        }).ToList(),
    };
}
