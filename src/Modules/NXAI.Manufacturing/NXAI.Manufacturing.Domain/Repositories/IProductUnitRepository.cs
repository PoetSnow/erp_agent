using NXAI.Manufacturing.Domain.Aggregates;
using NXAI.Manufacturing.Domain.Entities;

namespace NXAI.Manufacturing.Domain.Repositories;

/// <summary>
/// 生产 Unit 聚合仓储。负责 Unit、关键件组件及测试记录的加载与持久化。
/// </summary>
public interface IProductUnitRepository
{
    /// <summary>按主键加载 Unit，只读查询。</summary>
    Task<ProductUnit?> GetAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>按主键加载 Unit，用于写库上下文。</summary>
    Task<ProductUnit?> GetForWriteAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>批量按主键加载 Unit（写库）。</summary>
    Task<IReadOnlyList<ProductUnit>> GetByIdsForWriteAsync(
        IReadOnlyCollection<long> ids,
        CancellationToken cancellationToken = default);

    /// <summary>批量加载指定 Unit 的生效关键件组件。</summary>
    Task<IReadOnlyList<ProductUnitComponent>> GetActiveComponentsByUnitIdsAsync(
        IReadOnlyCollection<long> unitIds,
        CancellationToken cancellationToken = default);

    /// <summary>加载 Unit 已绑定的生效 BOM 行 Id。</summary>
    Task<IReadOnlyList<long>> GetActiveBoundBomLineIdsAsync(
        long productUnitId,
        CancellationToken cancellationToken = default);

    /// <summary>加载 Unit 指定 BOM 行的生效组件（写库）。</summary>
    Task<IReadOnlyList<ProductUnitComponent>> GetActiveComponentsByBomLineIdsAsync(
        long productUnitId,
        IReadOnlyCollection<long> bomLineIds,
        CancellationToken cancellationToken = default);

    /// <summary>统计 Unit 测试轮次。</summary>
    Task<int> CountTestsAsync(long productUnitId, CancellationToken cancellationToken = default);

    /// <summary>插入新 Unit。</summary>
    Task InsertAsync(ProductUnit unit, CancellationToken cancellationToken = default);

    /// <summary>更新 Unit。</summary>
    Task UpdateAsync(ProductUnit unit, CancellationToken cancellationToken = default);

    /// <summary>批量更新 Unit。</summary>
    Task UpdateRangeAsync(IReadOnlyList<ProductUnit> units, CancellationToken cancellationToken = default);

    /// <summary>插入测试记录。</summary>
    Task InsertTestAsync(ProductUnitTest test, CancellationToken cancellationToken = default);

    /// <summary>批量停用组件并插入新组件。</summary>
    Task ReplaceActiveComponentsAsync(
        IReadOnlyList<ProductUnitComponent> toDeactivate,
        IReadOnlyList<ProductUnitComponent> toInsert,
        CancellationToken cancellationToken = default);
}
