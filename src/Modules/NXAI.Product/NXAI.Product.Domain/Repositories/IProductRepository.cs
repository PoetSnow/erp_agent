using ProductEntity = NXAI.Product.Domain.Aggregates.Product;

namespace NXAI.Product.Domain.Repositories;

/// <summary>
/// 产品聚合仓储。Application 通过本接口加载/持久化 <see cref="ProductEntity"/>，不直接依赖 EF。
/// </summary>
public interface IProductRepository
{
    /// <summary>按主键加载产品，只读查询。</summary>
    Task<ProductEntity?> GetAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>按主键加载产品，用于写库上下文（可跟踪）。</summary>
    Task<ProductEntity?> GetForWriteAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>按主键批量加载产品（只读，用于 DTO 填充）。</summary>
    Task<IReadOnlyList<ProductEntity>> GetByIdsAsync(IReadOnlyList<long> ids, CancellationToken cancellationToken = default);

    /// <summary>检查编码是否已存在（可选排除指定 Id）。</summary>
    Task<bool> ExistsByCodeAsync(string code, long? excludeId, CancellationToken cancellationToken = default);

    /// <summary>插入新产品。</summary>
    Task InsertAsync(ProductEntity entity, CancellationToken cancellationToken = default);

    /// <summary>更新已变更的产品。</summary>
    Task UpdateAsync(ProductEntity entity, CancellationToken cancellationToken = default);

    /// <summary>按主键批量删除产品。</summary>
    Task DeleteAsync(long[] ids, CancellationToken cancellationToken = default);
}
