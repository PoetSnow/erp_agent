using NXAI.Manufacturing.Domain.Aggregates;
using NXAI.Manufacturing.Domain.Entities;
using NXAI.Manufacturing.Domain.Models;

namespace NXAI.Manufacturing.Domain.Repositories;

/// <summary>
/// 生产工单聚合仓储。Application 通过本接口加载/持久化工单及关联完工入库单。
/// </summary>
public interface IWorkOrderRepository
{
    /// <summary>按主键加载工单，只读查询。</summary>
    Task<WorkOrder?> GetAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>按主键加载工单，用于写库上下文。</summary>
    Task<WorkOrder?> GetForWriteAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>批量按主键加载工单（列表展示关联用）。</summary>
    Task<IReadOnlyList<WorkOrder>> GetByIdsAsync(
        IReadOnlyCollection<long> ids,
        CancellationToken cancellationToken = default);

    /// <summary>按主键加载完工入库单，只读查询。</summary>
    Task<WorkOrderReceipt?> GetReceiptAsync(long receiptId, CancellationToken cancellationToken = default);

    /// <summary>插入新工单聚合。</summary>
    Task InsertAsync(WorkOrder workOrder, CancellationToken cancellationToken = default);

    /// <summary>更新已变更的工单聚合。</summary>
    Task UpdateAsync(WorkOrder workOrder, CancellationToken cancellationToken = default);

    /// <summary>批量删除草稿工单（忽略非草稿 Id）。</summary>
    Task DeleteDraftsAsync(IReadOnlyCollection<long> ids, CancellationToken cancellationToken = default);

    /// <summary>加载工单作废所需的跨聚合事实上下文。</summary>
    Task<WorkOrderCancelContext> GetCancelContextAsync(long workOrderId, CancellationToken cancellationToken = default);
}
