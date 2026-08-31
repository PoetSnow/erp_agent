using NXAI.Product.Domain.Aggregates;

namespace NXAI.Product.Domain.Repositories;

/// <summary>
/// BOM 明细仓储。Application 通过本接口加载/持久化 <see cref="BomLine"/>，不直接依赖 EF。
/// </summary>
public interface IBomLineRepository
{
    /// <summary>按主键加载 BOM 明细，只读查询。</summary>
    Task<BomLine?> GetAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>按主键加载 BOM 明细，用于写库上下文（可跟踪）。</summary>
    Task<BomLine?> GetForWriteAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>插入新 BOM 明细。</summary>
    Task InsertAsync(BomLine entity, CancellationToken cancellationToken = default);

    /// <summary>更新已变更的 BOM 明细。</summary>
    Task UpdateAsync(BomLine entity, CancellationToken cancellationToken = default);

    /// <summary>按主键批量删除 BOM 明细。</summary>
    Task DeleteAsync(long[] ids, CancellationToken cancellationToken = default);
}
