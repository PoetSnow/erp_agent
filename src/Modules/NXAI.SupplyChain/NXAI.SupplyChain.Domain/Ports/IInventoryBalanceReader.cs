using NXAI.SupplyChain.Domain.Models;

namespace NXAI.SupplyChain.Domain.Ports;

/// <summary>
/// 库存余额读 Port：查询物料/产品在指定仓库的可用余额快照。
/// </summary>
public interface IInventoryBalanceReader
{
    /// <summary>获取指定仓库下某物料的库存余额快照。</summary>
    Task<InventoryBalanceSnapshot?> GetMaterialBalanceAsync(
        long warehouseId,
        long materialId,
        CancellationToken cancellationToken = default);

    /// <summary>获取指定仓库下某产品的库存余额快照。</summary>
    Task<InventoryBalanceSnapshot?> GetProductBalanceAsync(
        long warehouseId,
        long productId,
        CancellationToken cancellationToken = default);
}
