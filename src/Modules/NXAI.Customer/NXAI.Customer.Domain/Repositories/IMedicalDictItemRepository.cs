using NXAI.Customer.Domain.Aggregates;

namespace NXAI.Customer.Domain.Repositories;

/// <summary>
/// 医学字典项仓储。Application 通过本接口加载/持久化 <see cref="MedicalDictItem"/>，不直接依赖 EF。
/// </summary>
public interface IMedicalDictItemRepository
{
    /// <summary>按主键加载字典项，只读查询。</summary>
    Task<MedicalDictItem?> GetAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>按主键加载字典项，用于写库上下文（可跟踪）。</summary>
    Task<MedicalDictItem?> GetForWriteAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>检查同一字典下取值是否已存在（可选排除指定 Id）。</summary>
    Task<bool> ExistsByDictValueAsync(string dictCode, string value, long? excludeId, CancellationToken cancellationToken = default);

    /// <summary>插入新字典项。</summary>
    Task InsertAsync(MedicalDictItem entity, CancellationToken cancellationToken = default);

    /// <summary>更新已变更的字典项。</summary>
    Task UpdateAsync(MedicalDictItem entity, CancellationToken cancellationToken = default);

    /// <summary>按主键批量删除字典项。</summary>
    Task DeleteAsync(long[] ids, CancellationToken cancellationToken = default);
}
