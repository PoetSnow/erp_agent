using NXAI.SupplyChain.Domain.Entities;
using NXAI.SupplyChain.Domain.Models;
using NXAI.SupplyChain.Domain.Ports;

namespace NXAI.SupplyChain.Infrastructure.Readers;

internal sealed class InventoryBalanceReader(IEfBasicRepository<InventoryBalance> inventoryBalanceRepo) : IInventoryBalanceReader
{
    /// <inheritdoc />
    public async Task<InventoryBalanceSnapshot?> GetMaterialBalanceAsync(
        long warehouseId,
        long materialId,
        CancellationToken cancellationToken = default)
    {
        var entity = await inventoryBalanceRepo
            .Where(x => x.WarehouseId == warehouseId && x.MaterialId == materialId)
            .FirstOrDefaultAsync(cancellationToken);

        return entity is null
            ? null
            : new InventoryBalanceSnapshot
            {
                WarehouseId = entity.WarehouseId,
                MaterialId = entity.MaterialId,
                ProductId = entity.ProductId,
                QtyOnHand = entity.QtyOnHand,
            };
    }

    /// <inheritdoc />
    public async Task<InventoryBalanceSnapshot?> GetProductBalanceAsync(
        long warehouseId,
        long productId,
        CancellationToken cancellationToken = default)
    {
        var entity = await inventoryBalanceRepo
            .Where(x => x.WarehouseId == warehouseId && x.ProductId == productId)
            .FirstOrDefaultAsync(cancellationToken);

        return entity is null
            ? null
            : new InventoryBalanceSnapshot
            {
                WarehouseId = entity.WarehouseId,
                MaterialId = entity.MaterialId,
                ProductId = entity.ProductId,
                QtyOnHand = entity.QtyOnHand,
            };
    }
}
