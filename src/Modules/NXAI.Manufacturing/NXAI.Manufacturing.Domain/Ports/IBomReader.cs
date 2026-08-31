using NXAI.Manufacturing.Domain.Models;

namespace NXAI.Manufacturing.Domain.Ports;

/// <summary>
/// BOM 主数据读 Port：读取生产 BOM 头与物料明细行。
/// </summary>
public interface IBomReader
{
    /// <summary>按主键获取 BOM 头引用快照。</summary>
    Task<BomHeaderRef?> GetHeaderAsync(long bomId, CancellationToken cancellationToken = default);

    /// <summary>按 BOM Id 获取物料明细行列表。</summary>
    Task<IReadOnlyList<BomMaterialLineRef>> GetMaterialLinesAsync(long bomId, CancellationToken cancellationToken = default);
}
