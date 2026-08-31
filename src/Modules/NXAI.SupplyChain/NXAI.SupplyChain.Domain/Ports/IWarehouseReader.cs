using NXAI.SupplyChain.Domain.Models;

namespace NXAI.SupplyChain.Domain.Ports;

/// <summary>
/// 仓库主数据读 Port：从外域读取仓库引用快照。
/// </summary>
public interface IWarehouseReader
{
    /// <summary>按主键获取仓库引用快照。</summary>
    Task<WarehouseRef?> GetAsync(long warehouseId, CancellationToken cancellationToken = default);
}
