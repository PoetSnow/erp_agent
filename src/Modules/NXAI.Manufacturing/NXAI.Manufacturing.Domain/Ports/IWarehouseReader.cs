using NXAI.Manufacturing.Domain.Models;

namespace NXAI.Manufacturing.Domain.Ports;

/// <summary>
/// 仓库主数据读 Port：读取领料/入库仓库引用快照。
/// </summary>
public interface IWarehouseReader
{
    /// <summary>按主键获取仓库引用快照。</summary>
    Task<WarehouseRef?> GetAsync(long warehouseId, CancellationToken cancellationToken = default);
}
