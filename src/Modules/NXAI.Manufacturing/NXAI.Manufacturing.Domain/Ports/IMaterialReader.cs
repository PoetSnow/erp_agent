using NXAI.Manufacturing.Domain.Models;

namespace NXAI.Manufacturing.Domain.Ports;

/// <summary>
/// 物料主数据读 Port：读取物料编码、名称及序列号管理属性。
/// </summary>
public interface IMaterialReader
{
    /// <summary>按主键获取物料引用快照。</summary>
    Task<MaterialRef?> GetAsync(long materialId, CancellationToken cancellationToken = default);

    /// <summary>批量按主键获取物料引用快照。</summary>
    Task<IReadOnlyDictionary<long, MaterialRef>> GetManyAsync(
        IReadOnlyCollection<long> materialIds,
        CancellationToken cancellationToken = default);
}
