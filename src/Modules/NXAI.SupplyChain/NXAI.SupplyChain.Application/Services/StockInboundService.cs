using NXAI.SupplyChain.Application.Coordination;
using NXAI.SupplyChain.Application.Contracts.Dtos.StockInbound;
using NXAI.SupplyChain.Application.Contracts.Interfaces;
using NXAI.SupplyChain.Application.Mappers;
using NXAI.SupplyChain.Domain.Aggregates;
using NXAI.SupplyChain.Domain.Exceptions;
using NXAI.SupplyChain.Domain.Ports;
using NXAI.SupplyChain.Domain.Queries;
using NXAI.SupplyChain.Domain.Repositories;

namespace NXAI.SupplyChain.Application.Services;

/// <summary>
/// Application：Coordinator 校验 → Aggregate 行为 → Port 副作用 → Repository 落库。
/// </summary>
public sealed class StockInboundService(
    IStockInboundRepository stockInboundRepository,
    IStockInboundQuery stockInboundQuery,
    IPurchaseOrderRepository purchaseOrderRepository,
    IStockInboundNumberAllocator numberAllocator,
    InventoryReferenceCoordinator inventoryCoordinator,
    SupplyChainReferenceCoordinator referenceCoordinator,
    StockInboundContextLoader contextLoader) : AbstractAppService, IStockInboundService
{
    /// <inheritdoc />
    public async Task<ServiceResult<IdDto>> CreatePurchaseInboundAsync(PurchaseInboundCreationDto input)
    {
        input.TrimStringFields();
        try
        {
            var command = StockInboundCommandMapper.ToCreationCommand(input);
            var order = await purchaseOrderRepository.GetForWriteWithLinesAsync(command.PurchaseOrderId)
                ?? throw new PurchaseOrderNotFoundException();

            var (materialLabels, productLabels) = await referenceCoordinator.ResolvePurchaseInboundLabelsAsync(command, order);
            command.MaterialLabels = materialLabels;
            command.ProductLabels = productLabels;

            var pendingByPoLine = await contextLoader.GetPendingInboundQtyByPoLineAsync(order.Id);
            var inboundDate = command.InboundDate ?? DateTime.Now;
            var inboundNo = await numberAllocator.AllocateAsync(inboundDate);
            var draft = StockInbound.CreatePurchase(command, order, inboundNo.Value, pendingByPoLine);

            await stockInboundRepository.InsertAsync(draft.Inbound);
            await stockInboundRepository.InsertSerialsAsync(draft.DraftSerials);

            return new IdDto(draft.Inbound.Id);
        }
        catch (PurchaseOrderNotFoundException ex)
        {
            return Problem(HttpStatusCode.NotFound, ex.Message);
        }
        catch (PurchaseOrderDomainException ex)
        {
            return Problem(HttpStatusCode.BadRequest, ex.Message);
        }
        catch (InventorySerialDomainException ex)
        {
            return Problem(HttpStatusCode.BadRequest, ex.Message);
        }
        catch (StockInboundDomainException ex)
        {
            return Problem(HttpStatusCode.BadRequest, ex.Message);
        }
    }

    /// <inheritdoc />
    public async Task<ServiceResult> PostAsync(long stockInboundId)
    {
        try
        {
            var inbound = await stockInboundRepository.GetForWriteWithLinesAsync(stockInboundId)
                ?? throw new StockInboundNotFoundException();

            if (inbound.InboundType != StockInbound.InboundTypePurchase || !inbound.PurchaseOrderId.HasValue)
            {
                throw new StockInboundDomainException("生产入库请使用带产品序列号的过账接口");
            }

            var order = await purchaseOrderRepository.GetForWriteWithLinesAsync(inbound.PurchaseOrderId.Value)
                ?? throw new PurchaseOrderNotFoundException();

            var materialIds = order.Lines.Where(x => !x.IsDeleted && x.MaterialId.HasValue).Select(x => x.MaterialId!.Value).Distinct().ToList();
            var productIds = order.Lines.Where(x => !x.IsDeleted && x.ProductId.HasValue).Select(x => x.ProductId!.Value).Distinct().ToList();
            var materialLabels = materialIds.Count == 0
                ? new Dictionary<long, Domain.Models.MaterialRef>()
                : await referenceCoordinator.GetMaterialLabelsAsync(materialIds);
            var productLabels = productIds.Count == 0
                ? new Dictionary<long, Domain.Models.ProductRef>()
                : await referenceCoordinator.GetProductLabelsAsync(productIds);

            var serials = await stockInboundRepository.GetSerialsByInboundIdAsync(stockInboundId);
            var pendingByPoLine = await contextLoader.GetPendingInboundQtyByPoLineAsync(order.Id, excludeInboundId: inbound.Id);

            var plan = inbound.PostPurchase(order, pendingByPoLine, materialLabels, productLabels, serials.ToList());
            await inventoryCoordinator.ApplyInboundPostPlanAsync(plan);
            await purchaseOrderRepository.UpdateAsync(order);
            await stockInboundRepository.UpdateAsync(inbound);

            return ServiceResult();
        }
        catch (StockInboundNotFoundException ex)
        {
            return Problem(HttpStatusCode.NotFound, ex.Message);
        }
        catch (PurchaseOrderNotFoundException ex)
        {
            return Problem(HttpStatusCode.NotFound, ex.Message);
        }
        catch (PurchaseOrderDomainException ex)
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
        catch (StockInboundDomainException ex)
        {
            return Problem(HttpStatusCode.BadRequest, ex.Message);
        }
    }

    /// <inheritdoc />
    public async Task<ServiceResult> PostProductionAsync(long stockInboundId, ProductionInboundPostDto input)
    {
        try
        {
            var inbound = await stockInboundRepository.GetForWriteWithLinesAsync(stockInboundId)
                ?? throw new StockInboundNotFoundException();

            var plan = inbound.PostProduction(input.ProductSerialNos ?? []);
            await inventoryCoordinator.ApplyInboundPostPlanAsync(plan);
            await stockInboundRepository.UpdateAsync(inbound);

            return ServiceResult();
        }
        catch (StockInboundNotFoundException ex)
        {
            return Problem(HttpStatusCode.NotFound, ex.Message);
        }
        catch (InventorySerialDomainException ex)
        {
            return Problem(HttpStatusCode.BadRequest, ex.Message);
        }
        catch (InventoryDomainException ex)
        {
            return Problem(HttpStatusCode.BadRequest, ex.Message);
        }
        catch (StockInboundDomainException ex)
        {
            return Problem(HttpStatusCode.BadRequest, ex.Message);
        }
    }

    /// <inheritdoc />
    public async Task<PageModelDto<StockInboundDto>> GetPagedAsync(StockInboundSearchDto input)
    {
        input.TrimStringFields();
        var result = await stockInboundQuery.SearchAsync(new StockInboundSearchCriteria
        {
            Status = input.Status,
            PurchaseOrderId = input.PurchaseOrderId,
            WarehouseId = input.WarehouseId,
            InboundType = input.InboundType,
            WorkOrderId = input.WorkOrderId,
            Keywords = input.Keywords,
            Skip = input.SkipRows(),
            Take = input.PageSize,
        });

        if (result.Total == 0)
        {
            return new PageModelDto<StockInboundDto>(input);
        }

        var dtos = Mapper.Map<List<StockInboundDto>>(result.Items);
        return new PageModelDto<StockInboundDto>(input, dtos, result.Total);
    }

    /// <inheritdoc />
    public async Task<StockInboundDto?> GetAsync(long stockInboundId)
    {
        var entity = await stockInboundRepository.GetWithLinesAsync(stockInboundId);
        if (entity is null)
        {
            return null;
        }

        var dto = Mapper.Map<StockInboundDto>(entity);
        dto.Lines = entity.Lines.OrderBy(x => x.LineNo).Select(Mapper.Map<StockInboundLineDto>).ToList();

        var serials = await stockInboundRepository.GetSerialsByInboundIdAsync(stockInboundId);
        foreach (var lineDto in dto.Lines)
        {
            if (lineDto.MaterialId.HasValue)
            {
                lineDto.SerialNos = serials
                    .Where(x => x.MaterialId == lineDto.MaterialId)
                    .Select(x => x.SerialNo)
                    .ToList();
            }
            else if (lineDto.ProductId.HasValue)
            {
                lineDto.SerialNos = serials
                    .Where(x => x.ProductId == lineDto.ProductId)
                    .Select(x => x.SerialNo)
                    .ToList();
            }
        }

        return dto;
    }
}
