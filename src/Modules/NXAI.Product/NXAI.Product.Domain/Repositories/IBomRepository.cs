using NXAI.Product.Domain.Aggregates;

namespace NXAI.Product.Domain.Repositories;

/// <summary>
/// BOM 聚合仓储。Application 通过本接口加载/持久化 <see cref="Bom"/>，不直接依赖 EF。
/// </summary>
public interface IBomRepository
{
    /// <summary>按主键加载 BOM，只读查询。</summary>
    Task<Bom?> GetAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>按主键加载 BOM，用于写库上下文（可跟踪）。</summary>
    Task<Bom?> GetForWriteAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>检查编码是否已存在（可选排除指定 Id）。</summary>
    Task<bool> ExistsByCodeAsync(string code, long? excludeId, CancellationToken cancellationToken = default);

    /// <summary>插入新 BOM。</summary>
    Task InsertAsync(Bom entity, CancellationToken cancellationToken = default);

    /// <summary>更新已变更的 BOM。</summary>
    Task UpdateAsync(Bom entity, CancellationToken cancellationToken = default);

    /// <summary>按主键批量删除 BOM。</summary>
    Task DeleteAsync(long[] ids, CancellationToken cancellationToken = default);
}
