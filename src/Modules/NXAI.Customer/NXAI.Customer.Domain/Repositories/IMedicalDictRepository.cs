using NXAI.Customer.Domain.Aggregates;

namespace NXAI.Customer.Domain.Repositories;

/// <summary>
/// 医学字典聚合仓储。Application 通过本接口加载/持久化 <see cref="MedicalDict"/>，不直接依赖 EF。
/// </summary>
public interface IMedicalDictRepository
{
    /// <summary>按主键加载医学字典，只读查询。</summary>
    Task<MedicalDict?> GetAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>按主键加载医学字典，用于写库上下文（可跟踪）。</summary>
    Task<MedicalDict?> GetForWriteAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>检查编码是否已存在（可选排除指定 Id）。</summary>
    Task<bool> ExistsByCodeAsync(string code, long? excludeId, CancellationToken cancellationToken = default);

    /// <summary>按字典编码加载医疗字典。</summary>
    Task<MedicalDict?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);

    /// <summary>插入新医学字典。</summary>
    Task InsertAsync(MedicalDict entity, CancellationToken cancellationToken = default);

    /// <summary>更新已变更的医学字典。</summary>
    Task UpdateAsync(MedicalDict entity, CancellationToken cancellationToken = default);

    /// <summary>按主键批量删除医学字典。</summary>
    Task DeleteAsync(long[] ids, CancellationToken cancellationToken = default);
}
