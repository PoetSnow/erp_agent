using NXAI.SupplyChain.Application.Coordination;
using NXAI.SupplyChain.Application.Contracts.Dtos.ManufacturingInventory;
using NXAI.SupplyChain.Application.Contracts.Exceptions;
using NXAI.SupplyChain.Application.Contracts.Interfaces;
using NXAI.SupplyChain.Domain.Aggregates;
using NXAI.SupplyChain.Domain.Exceptions;
using NXAI.SupplyChain.Domain.Models;
using NXAI.SupplyChain.Domain.Ports;
using NXAI.SupplyChain.Domain.Repositories;

namespace NXAI.SupplyChain.Application.Services;

public sealed class ManufacturingInventoryService(
    IStockInboundRepository stockInboundRepository,
    IPurchaseOrderRepository purchaseOrderRepository,
    IStockInboundNumberAllocator numberAllocator,
    InventoryReferenceCoordinator inventoryCoordinator,
    SupplyChainReferenceCoordinator referenceCoordinator,
    StockInboundContextLoader contextLoader) : AbstractAppService, IManufacturingInventoryService
{
    /// <inheritdoc />
    public Task IssueMaterialsAsync(MaterialIssueDto dto, CancellationToken cancellationToken = default) =>
        ExecuteAsync(() => inventoryCoordinator.IssueMaterialsAsync(ToCommand(dto), cancellationToken));

    /// <inheritdoc />
    public Task ValidateIssueMaterialsAsync(MaterialIssueDto dto, CancellationToken cancellationToken = default) =>
        ExecuteAsync(() => inventoryCoordinator.ValidateIssueMaterialsAsync(ToCommand(dto), cancellationToken));

    /// <inheritdoc />
    public Task ValidateMaterialSerialsForIssueAsync(
        long warehouseId,
        long materialId,
        IReadOnlyList<string> serialNos,
        CancellationToken cancellationToken = default) =>
        ExecuteAsync(() => inventoryCoordinator.ValidateMaterialSerialsForIssueAsync(
            warehouseId,
            materialId,
            serialNos,
            cancellationToken));

    /// <inheritdoc />
    public Task IssueMaterialSerialsToWorkOrderAsync(
        long workOrderId,
        long warehouseId,
        long materialId,
        IReadOnlyList<string> serialNos,
        CancellationToken cancellationToken = default) =>
        ExecuteAsync(() => inventoryCoordinator.IssueMaterialSerialsToWorkOrderAsync(
            workOrderId,
            warehouseId,
            materialId,
            serialNos,
            cancellationToken));

    /// <inheritdoc />
    public async Task<InventorySerialRefDto?> GetMaterialSerialAsync(
        long materialId,
        string serialNo,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var serial = await inventoryCoordinator.GetMaterialSerialAsync(materialId, serialNo, cancellationToken);
            return serial is null
                ? null
                : new InventorySerialRefDto
                {
                    Id = serial.Id,
                    WorkOrderId = serial.WorkOrderId,
                };
        }
        catch (InventorySerialDomainException ex)
        {
            throw new SupplyChainInventoryException(ex.Message);
        }
    }

    /// <inheritdoc />
    public Task ValidateMaterialSerialForAssembleAsync(
        long workOrderId,
        long materialId,
        string serialNo,
        long productUnitId,
        CancellationToken cancellationToken = default) =>
        ExecuteAsync(() => inventoryCoordinator.ValidateMaterialSerialForAssembleAsync(
            workOrderId,
            materialId,
            serialNo,
            productUnitId,
            cancellationToken));

    /// <inheritdoc />
    public Task MarkSerialAssembledAsync(
        long workOrderId,
        long materialId,
        string serialNo,
        long productUnitId,
        CancellationToken cancellationToken = default) =>
        ExecuteAsync(() => inventoryCoordinator.MarkSerialAssembledAsync(
            workOrderId,
            materialId,
            serialNo,
            productUnitId,
            cancellationToken));

    /// <inheritdoc />
    public async Task<long> CreateProductionInboundDraftAsync(
        ProductionInboundCreationDto dto,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var command = ToCommand(dto);
            await referenceCoordinator.ValidateProductionInboundAsync(
                command.WarehouseId,
                command.ProductId,
                command.UomId,
                cancellationToken);

            var inboundDate = command.InboundDate ?? DateTime.Now;
            var inboundNo = await numberAllocator.AllocateAsync(inboundDate, cancellationToken);
            var inbound = StockInbound.CreateProduction(command, inboundNo.Value);
            await stockInboundRepository.InsertAsync(inbound, cancellationToken);
            return inbound.Id;
        }
        catch (StockInboundDomainException ex)
        {
            throw new SupplyChainInventoryException(ex.Message);
        }
        catch (PurchaseOrderDomainException ex)
        {
            throw new SupplyChainInventoryException(ex.Message);
        }
    }

    /// <inheritdoc />
    public Task PostStockInboundAsync(long stockInboundId, CancellationToken cancellationToken = default) =>
        ExecuteAsync(async () =>
        {
            var inbound = await stockInboundRepository.GetForWriteWithLinesAsync(stockInboundId, cancellationToken)
                ?? throw new StockInboundNotFoundException();

            if (!inbound.PurchaseOrderId.HasValue)
            {
                throw new StockInboundDomainException("非采购入库单");
            }

            var order = await purchaseOrderRepository.GetForWriteWithLinesAsync(inbound.PurchaseOrderId.Value, cancellationToken)
                ?? throw new PurchaseOrderNotFoundException();

            var materialIds = order.Lines.Where(x => !x.IsDeleted && x.MaterialId.HasValue).Select(x => x.MaterialId!.Value).Distinct().ToList();
            var productIds = order.Lines.Where(x => !x.IsDeleted && x.ProductId.HasValue).Select(x => x.ProductId!.Value).Distinct().ToList();
            var materialLabels = materialIds.Count == 0 ? new Dictionary<long, MaterialRef>() : await referenceCoordinator.GetMaterialLabelsAsync(materialIds, cancellationToken);
            var productLabels = productIds.Count == 0 ? new Dictionary<long, ProductRef>() : await referenceCoordinator.GetProductLabelsAsync(productIds, cancellationToken);

            var serials = await stockInboundRepository.GetSerialsByInboundIdAsync(stockInboundId, cancellationToken);
            var pendingByPoLine = await contextLoader.GetPendingInboundQtyByPoLineAsync(order.Id, excludeInboundId: inbound.Id, cancellationToken);

            var plan = inbound.PostPurchase(order, pendingByPoLine, materialLabels, productLabels, serials.ToList());
            await inventoryCoordinator.ApplyInboundPostPlanAsync(plan, cancellationToken);
            await purchaseOrderRepository.UpdateAsync(order, cancellationToken);
            await stockInboundRepository.UpdateAsync(inbound, cancellationToken);
        });

    /// <inheritdoc />
    public Task PostProductionInboundWithSerialsAsync(
        long stockInboundId,
        IReadOnlyList<string> productSerialNos,
        CancellationToken cancellationToken = default) =>
        ExecuteAsync(async () =>
        {
            var inbound = await stockInboundRepository.GetForWriteWithLinesAsync(stockInboundId, cancellationToken)
                ?? throw new StockInboundNotFoundException();

            var plan = inbound.PostProduction(productSerialNos);
            await inventoryCoordinator.ApplyInboundPostPlanAsync(plan, cancellationToken);
            await stockInboundRepository.UpdateAsync(inbound, cancellationToken);
        });

    /// <inheritdoc />
    public Task ApplyMaterialReturnPostAsync(MaterialReturnPostDto dto, CancellationToken cancellationToken = default) =>
        ExecuteAsync(() => inventoryCoordinator.ApplyMaterialReturnPostPlanAsync(ToPlan(dto), cancellationToken));

    private static MaterialIssueCommand ToCommand(MaterialIssueDto dto) => new()
    {
        WarehouseId = dto.WarehouseId,
        BizDocId = dto.BizDocId,
        TransactionNoPrefix = dto.TransactionNoPrefix,
        WarehouseDisplayName = dto.WarehouseDisplayName,
        Lines = dto.Lines.Select(x => new MaterialIssueLineCommand
        {
            MaterialId = x.MaterialId,
            Qty = x.Qty,
            BizDocLineId = x.BizDocLineId,
            SerialNos = x.SerialNos,
            MaterialDisplayName = x.MaterialDisplayName,
        }).ToList(),
    };

    private static ProductionInboundCreationCommand ToCommand(ProductionInboundCreationDto dto) => new()
    {
        WorkOrderId = dto.WorkOrderId,
        WarehouseId = dto.WarehouseId,
        ProductId = dto.ProductId,
        Qty = dto.Qty,
        UomId = dto.UomId,
        InboundDate = dto.InboundDate,
        Remark = dto.Remark,
        ProductSerialNos = dto.ProductSerialNos,
    };

    private static MaterialReturnPostPlan ToPlan(MaterialReturnPostDto dto) => new()
    {
        PostedTime = DateTime.Now,
        LedgerLines = dto.LedgerLines.Select(x => new InventoryLedgerLineCommand
        {
            WarehouseId = x.WarehouseId,
            MaterialId = x.MaterialId,
            Qty = x.Qty,
            TransactionType = x.TransactionType,
            BizType = x.BizType,
            BizDocId = x.BizDocId,
            BizDocLineId = x.BizDocLineId,
            TransactionNo = x.TransactionNo,
        }).ToList(),
        ReturnedSerials = dto.ReturnedSerials.Select(x => new ReturnMaterialSerialToWarehouseCommand
        {
            WorkOrderId = x.WorkOrderId,
            WarehouseId = x.WarehouseId,
            MaterialId = x.MaterialId,
            SerialNos = x.SerialNos,
        }).ToList(),
    };

    private static async Task ExecuteAsync(Func<Task> action)
    {
        try
        {
            await action();
        }
        catch (InventoryDomainException ex)
        {
            throw new SupplyChainInventoryException(ex.Message);
        }
        catch (InventorySerialDomainException ex)
        {
            throw new SupplyChainInventoryException(ex.Message);
        }
        catch (StockInboundDomainException ex)
        {
            throw new SupplyChainInventoryException(ex.Message);
        }
        catch (PurchaseOrderNotFoundException ex)
        {
            throw new SupplyChainInventoryException(ex.Message);
        }
        catch (PurchaseOrderDomainException ex)
        {
            throw new SupplyChainInventoryException(ex.Message);
        }
    }
}
