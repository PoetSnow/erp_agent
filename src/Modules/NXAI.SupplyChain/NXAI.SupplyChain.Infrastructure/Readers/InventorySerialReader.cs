using NXAI.SupplyChain.Domain.Entities;
using NXAI.SupplyChain.Domain.Models;
using NXAI.SupplyChain.Domain.Ports;

namespace NXAI.SupplyChain.Infrastructure.Readers;

internal sealed class InventorySerialReader(IEfBasicRepository<InventorySerial> inventorySerialRepo) : IInventorySerialReader
{
    /// <inheritdoc />
    public async Task<InventorySerialSnapshot?> GetMaterialSerialAsync(
        long materialId,
        string serialNo,
        CancellationToken cancellationToken = default)
    {
        var entity = await inventorySerialRepo
            .Where(x => x.MaterialId == materialId && x.SerialNo == serialNo.Trim())
            .FirstOrDefaultAsync(cancellationToken);

        return entity is null ? null : ToSnapshot(entity);
    }

    /// <inheritdoc />
    public async Task<InventorySerialSnapshot?> GetProductSerialAsync(
        long productId,
        string serialNo,
        CancellationToken cancellationToken = default)
    {
        var entity = await inventorySerialRepo
            .Where(x => x.ProductId == productId && x.SerialNo == serialNo.Trim())
            .FirstOrDefaultAsync(cancellationToken);

        return entity is null ? null : ToSnapshot(entity);
    }

    /// <inheritdoc />
    public async Task<bool> MaterialSerialExistsAsync(
        long materialId,
        string serialNo,
        CancellationToken cancellationToken = default) =>
        await inventorySerialRepo
            .Where(x => x.MaterialId == materialId && x.SerialNo == serialNo.Trim())
            .AnyAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<bool> ProductSerialExistsAsync(
        long productId,
        string serialNo,
        CancellationToken cancellationToken = default) =>
        await inventorySerialRepo
            .Where(x => x.ProductId == productId && x.SerialNo == serialNo.Trim())
            .AnyAsync(cancellationToken);

    private static InventorySerialSnapshot ToSnapshot(InventorySerial entity) => new()
    {
        Id = entity.Id,
        MaterialId = entity.MaterialId,
        ProductId = entity.ProductId,
        SerialNo = entity.SerialNo,
        Status = entity.Status,
        WarehouseId = entity.WarehouseId,
        WorkOrderId = entity.WorkOrderId,
        ProductUnitId = entity.ProductUnitId,
    };
}
