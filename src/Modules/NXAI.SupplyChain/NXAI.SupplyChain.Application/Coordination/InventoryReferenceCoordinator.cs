using NXAI.SupplyChain.Domain.Constants;
using NXAI.SupplyChain.Domain.Models;
using NXAI.SupplyChain.Domain.Ports;
using NXAI.SupplyChain.Domain.Rules;

namespace NXAI.SupplyChain.Application.Coordination;

/// <summary>
/// 库存/序列号：Reader 加载 → Rules 校验 → Port 写副作用。
/// </summary>
public sealed class InventoryReferenceCoordinator(
    IInventoryBalanceReader balanceReader,
    IInventorySerialReader serialReader,
    IInventoryLedgerPort ledgerPort,
    IInventorySerialPort serialPort)
{
    public async Task ValidateIssueMaterialsAsync(MaterialIssueCommand command, CancellationToken cancellationToken = default)
    {
        command.EnsureValid();

        foreach (var line in command.Lines)
        {
            var balance = await balanceReader.GetMaterialBalanceAsync(command.WarehouseId, line.MaterialId, cancellationToken);
            var materialLabel = string.IsNullOrWhiteSpace(line.MaterialDisplayName)
                ? $"ID={line.MaterialId}"
                : line.MaterialDisplayName;
            InventoryBalanceRules.EnsureSufficient(balance, line.Qty, materialLabel, command.WarehouseDisplayName);
        }
    }

    public async Task IssueMaterialsAsync(MaterialIssueCommand command, CancellationToken cancellationToken = default)
    {
        await ValidateIssueMaterialsAsync(command, cancellationToken);

        foreach (var (line, index) in command.Lines.Select((line, index) => (line, index)))
        {
            await ledgerPort.ApplyLineAsync(new InventoryLedgerLineCommand
            {
                WarehouseId = command.WarehouseId,
                MaterialId = line.MaterialId,
                Qty = line.Qty,
                TransactionType = 2,
                BizType = (int)StockBizType.ProductionIssue,
                BizDocId = command.BizDocId,
                BizDocLineId = line.BizDocLineId ?? 0,
                TransactionNo = $"{command.TransactionNoPrefix}-{index + 1:0000}",
            }, cancellationToken);
        }
    }

    public async Task ValidateMaterialSerialsForIssueAsync(
        long warehouseId,
        long materialId,
        IReadOnlyList<string> serialNos,
        CancellationToken cancellationToken = default)
    {
        foreach (var serialNo in SerialNumberRules.Normalize(serialNos))
        {
            var snapshot = await serialReader.GetMaterialSerialAsync(materialId, serialNo, cancellationToken);
            InventorySerialRules.EnsureForWorkOrderIssue(
                InventorySerialRules.EnsureExists(snapshot, serialNo),
                warehouseId);
        }
    }

    public async Task IssueMaterialSerialsToWorkOrderAsync(
        long workOrderId,
        long warehouseId,
        long materialId,
        IReadOnlyList<string> serialNos,
        CancellationToken cancellationToken = default)
    {
        var writes = new List<UpdateInventorySerialWriteCommand>();
        foreach (var serialNo in SerialNumberRules.Normalize(serialNos))
        {
            var snapshot = await serialReader.GetMaterialSerialAsync(materialId, serialNo, cancellationToken);
            InventorySerialRules.EnsureForWorkOrderIssue(
                InventorySerialRules.EnsureExists(snapshot, serialNo),
                warehouseId);
            writes.Add(new UpdateInventorySerialWriteCommand(
                snapshot!.Id,
                InventorySerialStatus.Issued,
                WorkOrderId: workOrderId));
        }

        await serialPort.UpdateSerialsAsync(writes, cancellationToken);
    }

    public async Task ValidateProductSerialsForOutboundAsync(
        long warehouseId,
        long productId,
        IReadOnlyList<string> serialNos,
        CancellationToken cancellationToken = default)
    {
        foreach (var serialNo in SerialNumberRules.Normalize(serialNos))
        {
            var snapshot = await serialReader.GetProductSerialAsync(productId, serialNo, cancellationToken);
            InventorySerialRules.EnsureForSalesOutbound(
                InventorySerialRules.EnsureExists(snapshot, serialNo),
                warehouseId);
        }
    }

    public async Task<Dictionary<(long ProductId, string SerialNo), long?>> ResolveProductSerialIdsAsync(
        SalesOutboundCreationCommand command,
        CancellationToken cancellationToken = default)
    {
        var result = new Dictionary<(long ProductId, string SerialNo), long?>();
        foreach (var line in command.Lines)
        {
            foreach (var serialNo in line.ProductSerialNos.Select(x => x.Trim()))
            {
                var key = (line.ProductId, serialNo);
                if (result.ContainsKey(key))
                {
                    continue;
                }

                var snapshot = await serialReader.GetProductSerialAsync(line.ProductId, serialNo, cancellationToken);
                result[key] = snapshot?.Id;
            }
        }

        return result;
    }

    public async Task<InventorySerialSnapshot?> GetMaterialSerialAsync(
        long materialId,
        string serialNo,
        CancellationToken cancellationToken = default) =>
        await serialReader.GetMaterialSerialAsync(materialId, serialNo, cancellationToken);

    public async Task ValidateMaterialSerialForAssembleAsync(
        long workOrderId,
        long materialId,
        string serialNo,
        long productUnitId,
        CancellationToken cancellationToken = default)
    {
        var normalized = serialNo.Trim();
        var snapshot = await serialReader.GetMaterialSerialAsync(materialId, normalized, cancellationToken);
        InventorySerialRules.EnsureForAssembleOrRebindToUnit(
            InventorySerialRules.EnsureExists(snapshot, normalized),
            workOrderId,
            productUnitId);
    }

    public async Task MarkSerialAssembledAsync(
        long workOrderId,
        long materialId,
        string serialNo,
        long productUnitId,
        CancellationToken cancellationToken = default)
    {
        var normalized = serialNo.Trim();
        var snapshot = await serialReader.GetMaterialSerialAsync(materialId, normalized, cancellationToken);
        var serial = InventorySerialRules.EnsureExists(snapshot, normalized);
        InventorySerialRules.EnsureForAssembleOrRebindToUnit(serial, workOrderId, productUnitId);

        if (serial.Status == InventorySerialStatus.Assembled && serial.ProductUnitId == productUnitId)
        {
            return;
        }

        await serialPort.UpdateSerialsAsync(
        [
            new UpdateInventorySerialWriteCommand(
                serial.Id,
                InventorySerialStatus.Assembled,
                ProductUnitId: productUnitId),
        ],
        cancellationToken);
    }

    public async Task ValidateLedgerLinesAsync(
        IReadOnlyList<InventoryLedgerLineCommand> lines,
        CancellationToken cancellationToken = default)
    {
        foreach (var line in lines.Where(x => x.TransactionType == 2))
        {
            if (line.MaterialId.HasValue)
            {
                var balance = await balanceReader.GetMaterialBalanceAsync(line.WarehouseId, line.MaterialId.Value, cancellationToken);
                InventoryBalanceRules.EnsureSufficient(balance, line.Qty, $"ID={line.MaterialId}");
            }
            else if (line.ProductId.HasValue)
            {
                var balance = await balanceReader.GetProductBalanceAsync(line.WarehouseId, line.ProductId.Value, cancellationToken);
                var productLabel = string.IsNullOrWhiteSpace(line.ItemLabel)
                    ? $"ID={line.ProductId.Value}"
                    : line.ItemLabel;
                InventoryBalanceRules.EnsureProductSufficient(balance, line.Qty, productLabel);
            }
        }
    }

    public async Task ApplyInboundPostPlanAsync(StockInboundPostPlan plan, CancellationToken cancellationToken = default)
    {
        await ValidateLedgerLinesAsync(plan.LedgerLines, cancellationToken);

        foreach (var line in plan.LedgerLines)
        {
            await ledgerPort.ApplyLineAsync(line, cancellationToken);
        }

        foreach (var command in plan.MaterialSerials)
        {
            var writes = new List<RegisterMaterialSerialWriteCommand>();
            foreach (var serialNo in SerialNumberRules.Normalize(command.SerialNos))
            {
                var exists = await serialReader.MaterialSerialExistsAsync(command.MaterialId, serialNo, cancellationToken);
                InventorySerialRules.EnsureNotExists(exists, serialNo);
                writes.Add(new RegisterMaterialSerialWriteCommand(
                    command.StockInboundId,
                    command.WarehouseId,
                    command.MaterialId,
                    serialNo));
            }

            await serialPort.RegisterMaterialSerialsAsync(writes, cancellationToken);
        }

        foreach (var command in plan.ProductSerials)
        {
            var writes = new List<RegisterProductSerialWriteCommand>();
            foreach (var serialNo in SerialNumberRules.Normalize(command.SerialNos))
            {
                var exists = await serialReader.ProductSerialExistsAsync(command.ProductId, serialNo, cancellationToken);
                InventorySerialRules.EnsureProductNotExists(exists, serialNo);
                writes.Add(new RegisterProductSerialWriteCommand(
                    command.StockInboundId,
                    command.WarehouseId,
                    command.ProductId,
                    serialNo,
                    command.WorkOrderId,
                    command.ProductUnitId));
            }

            await serialPort.RegisterProductSerialsAsync(writes, cancellationToken);
        }
    }

    public async Task ApplyOutboundPostPlanAsync(StockOutboundPostPlan plan, CancellationToken cancellationToken = default)
    {
        await ValidateLedgerLinesAsync(plan.LedgerLines, cancellationToken);

        foreach (var line in plan.LedgerLines)
        {
            await ledgerPort.ApplyLineAsync(line, cancellationToken);
        }

        foreach (var command in plan.SoldSerials)
        {
            var writes = new List<UpdateInventorySerialWriteCommand>();
            foreach (var serialNo in SerialNumberRules.Normalize(command.SerialNos))
            {
                var snapshot = await serialReader.GetProductSerialAsync(command.ProductId, serialNo, cancellationToken);
                InventorySerialRules.EnsureForMarkSold(InventorySerialRules.EnsureExists(snapshot, serialNo));
                writes.Add(new UpdateInventorySerialWriteCommand(snapshot!.Id, InventorySerialStatus.Sold));
            }

            await serialPort.UpdateSerialsAsync(writes, cancellationToken);
        }
    }

    public async Task ApplyPurchaseReturnPostPlanAsync(PurchaseReturnPostPlan plan, CancellationToken cancellationToken = default)
    {
        await ValidateLedgerLinesAsync(plan.LedgerLines, cancellationToken);

        foreach (var line in plan.LedgerLines)
        {
            await ledgerPort.ApplyLineAsync(line, cancellationToken);
        }

        foreach (var command in plan.RemovedSerials)
        {
            var writes = new List<UpdateInventorySerialWriteCommand>();
            foreach (var serialNo in SerialNumberRules.Normalize(command.SerialNos))
            {
                var snapshot = await serialReader.GetMaterialSerialAsync(command.MaterialId, serialNo, cancellationToken);
                InventorySerialRules.EnsureForPurchaseReturn(InventorySerialRules.EnsureExists(snapshot, serialNo));
                writes.Add(new UpdateInventorySerialWriteCommand(snapshot!.Id, InventorySerialStatus.ReturnedToSupplier));
            }

            await serialPort.UpdateSerialsAsync(writes, cancellationToken);
        }
    }

    public async Task ApplyMaterialReturnPostPlanAsync(MaterialReturnPostPlan plan, CancellationToken cancellationToken = default)
    {
        foreach (var line in plan.LedgerLines)
        {
            await ledgerPort.ApplyLineAsync(line, cancellationToken);
        }

        foreach (var command in plan.ReturnedSerials)
        {
            var writes = new List<UpdateInventorySerialWriteCommand>();
            foreach (var serialNo in SerialNumberRules.Normalize(command.SerialNos))
            {
                var snapshot = await serialReader.GetMaterialSerialAsync(command.MaterialId, serialNo, cancellationToken);
                InventorySerialRules.EnsureForMaterialReturn(
                    InventorySerialRules.EnsureExists(snapshot, serialNo),
                    command.WorkOrderId);
                writes.Add(new UpdateInventorySerialWriteCommand(
                    snapshot!.Id,
                    InventorySerialStatus.Returned,
                    WarehouseId: command.WarehouseId,
                    ClearWorkOrderId: true,
                    ClearProductUnitId: true));
            }

            await serialPort.UpdateSerialsAsync(writes, cancellationToken);
        }
    }
}
