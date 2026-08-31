using NXAI.Sales.Domain.Aggregates;

namespace NXAI.Sales.Domain.Repositories;

/// <summary>
/// 销售单聚合仓储。Application 通过本接口加载/持久化 <see cref="SalesOrder"/>，不直接依赖 EF。
/// </summary>
public interface ISalesOrderRepository
{
    /// <summary>按主键加载销售单（含明细行与套装行），用于写库上下文（主库、可跟踪）。</summary>
    Task<SalesOrder?> GetForWriteWithLinesAndKitsAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>按主键加载销售单（含明细行与套装行），只读查询。</summary>
    Task<SalesOrder?> GetWithLinesAndKitsAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>按主键加载销售单（含明细行），用于写库上下文（主库、可跟踪）。</summary>
    Task<SalesOrder?> GetForWriteWithLinesAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>按明细行 Id 加载所属销售单（含明细行），用于写库上下文（主库、可跟踪）。</summary>
    Task<SalesOrder?> GetForWriteByLineIdAsync(long salesOrderLineId, CancellationToken cancellationToken = default);

    /// <summary>按幂等键查找已存在的销售单（创建去重用）。</summary>
    Task<SalesOrder?> FindByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken = default);

    /// <summary>插入新销售单聚合。</summary>
    Task InsertAsync(SalesOrder order, CancellationToken cancellationToken = default);

    /// <summary>更新已变更的销售单聚合（含明细行与套装行变更）。</summary>
    Task UpdateAsync(SalesOrder order, CancellationToken cancellationToken = default);
}
