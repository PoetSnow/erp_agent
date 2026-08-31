using NXAI.SupplyChain.Domain.Aggregates;

namespace NXAI.SupplyChain.Domain.Repositories;

/// <summary>
/// 采购单聚合仓储。Application 通过本接口加载/持久化 <see cref="PurchaseOrder"/>，不直接依赖 EF。
/// </summary>
public interface IPurchaseOrderRepository
{
    /// <summary>按主键加载采购单（含明细行），用于写库上下文（主库、可跟踪）。</summary>
    Task<PurchaseOrder?> GetForWriteWithLinesAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>按主键加载采购单（含明细行），只读查询。</summary>
    Task<PurchaseOrder?> GetWithLinesAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>按幂等键查找已存在的采购单（创建去重用）。</summary>
    Task<PurchaseOrder?> FindByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken = default);

    /// <summary>插入新采购单聚合。</summary>
    Task InsertAsync(PurchaseOrder order, CancellationToken cancellationToken = default);

    /// <summary>更新已变更的采购单聚合（含明细行变更）。</summary>
    Task UpdateAsync(PurchaseOrder order, CancellationToken cancellationToken = default);
}
