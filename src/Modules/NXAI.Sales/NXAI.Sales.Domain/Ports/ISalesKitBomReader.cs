using NXAI.Sales.Domain.Models;

namespace NXAI.Sales.Domain.Ports;

/// <summary>
/// 销售套装 BOM 读 Port：从外域读取套装头与明细行引用快照。
/// </summary>
public interface ISalesKitBomReader
{
    /// <summary>按主键获取销售套装头引用快照。</summary>
    Task<SalesKitBomHeaderRef?> GetHeaderAsync(long salesKitBomId, CancellationToken cancellationToken = default);

    /// <summary>按主键获取销售套装 BOM 明细行引用快照列表。</summary>
    Task<IReadOnlyList<SalesKitBomLineRef>> GetLinesAsync(long salesKitBomId, CancellationToken cancellationToken = default);
}
