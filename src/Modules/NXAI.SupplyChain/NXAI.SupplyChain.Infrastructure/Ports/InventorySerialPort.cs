using Microsoft.EntityFrameworkCore;
using NXAI.Infra.IdGenerater.Yitter;
using NXAI.Infra.Repository;
using NXAI.SupplyChain.Domain.Constants;
using NXAI.SupplyChain.Domain.Entities;
using NXAI.SupplyChain.Domain.Models;
using NXAI.SupplyChain.Domain.Ports;

namespace NXAI.SupplyChain.Infrastructure.Ports;

internal sealed class InventorySerialPort(
    IEfBasicRepository<InventorySerial> inventorySerialRepo) : IInventorySerialPort
{
    /// <inheritdoc />
    public async Task RegisterMaterialSerialsAsync(
        IReadOnlyList<RegisterMaterialSerialWriteCommand> commands,
        CancellationToken cancellationToken = default)
    {
        foreach (var command in commands)
        {
            await inventorySerialRepo.InsertAsync(new InventorySerial
            {
                Id = IdGenerater.GetNextId(),
                MaterialId = command.MaterialId,
                SerialNo = command.SerialNo,
                WarehouseId = command.WarehouseId,
                Status = InventorySerialStatus.InStock,
                StockInboundId = command.StockInboundId,
            }, cancellationToken);
        }
    }

    /// <inheritdoc />
    public async Task RegisterProductSerialsAsync(
        IReadOnlyList<RegisterProductSerialWriteCommand> commands,
        CancellationToken cancellationToken = default)
    {
        foreach (var command in commands)
        {
            await inventorySerialRepo.InsertAsync(new InventorySerial
            {
                Id = IdGenerater.GetNextId(),
                ProductId = command.ProductId,
                SerialNo = command.SerialNo,
                WarehouseId = command.WarehouseId,
                Status = InventorySerialStatus.InStock,
                StockInboundId = command.StockInboundId,
                WorkOrderId = command.WorkOrderId,
                ProductUnitId = command.ProductUnitId,
            }, cancellationToken);
        }
    }

    /// <inheritdoc />
    public async Task UpdateSerialsAsync(
        IReadOnlyList<UpdateInventorySerialWriteCommand> commands,
        CancellationToken cancellationToken = default)
    {
        foreach (var command in commands)
        {
            var serial = await inventorySerialRepo
                .Where(x => x.Id == command.SerialId, writeDb: true, noTracking: false)
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new InvalidOperationException($"序列号档案[{command.SerialId}]不存在");

            serial.Status = command.Status;
            if (command.WarehouseId.HasValue)
            {
                serial.WarehouseId = command.WarehouseId.Value;
            }

            if (command.ClearWorkOrderId)
            {
                serial.WorkOrderId = null;
            }
            else if (command.WorkOrderId.HasValue)
            {
                serial.WorkOrderId = command.WorkOrderId;
            }

            if (command.ClearProductUnitId)
            {
                serial.ProductUnitId = null;
            }
            else if (command.ProductUnitId.HasValue)
            {
                serial.ProductUnitId = command.ProductUnitId;
            }

            await inventorySerialRepo.UpdateAsync(serial, cancellationToken);
        }
    }
}
