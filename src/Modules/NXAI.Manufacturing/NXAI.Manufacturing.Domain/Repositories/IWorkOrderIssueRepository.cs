using NXAI.Manufacturing.Domain.Aggregates;
using NXAI.Manufacturing.Domain.Entities;

namespace NXAI.Manufacturing.Domain.Repositories;

/// <summary>
/// 领料单聚合仓储。负责领料单头、明细行及序列号子表的加载与持久化。
/// </summary>
public interface IWorkOrderIssueRepository
{
    /// <summary>按主键加载领料单，只读查询。</summary>
    Task<WorkOrderIssue?> GetAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>按主键加载领料单，用于写库上下文。</summary>
    Task<WorkOrderIssue?> GetForWriteAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>加载领料单明细行（可按行号排序）。</summary>
    Task<IReadOnlyList<WorkOrderIssueLine>> GetLinesAsync(
        long issueId,
        bool writeDb = false,
        CancellationToken cancellationToken = default);

    /// <summary>加载领料单序列号明细。</summary>
    Task<IReadOnlyList<WorkOrderIssueSerial>> GetSerialsAsync(
        long issueId,
        CancellationToken cancellationToken = default);

    /// <summary>按行 Id 分组的序列号映射。</summary>
    Task<IReadOnlyDictionary<long, List<string>>> GetSerialMapByLineAsync(
        long issueId,
        CancellationToken cancellationToken = default);

    /// <summary>工单是否已有草稿领料单。</summary>
    Task<bool> HasDraftForWorkOrderAsync(long workOrderId, CancellationToken cancellationToken = default);

    /// <summary>按 BOM 行汇总已过账领料数量。</summary>
    Task<IReadOnlyDictionary<long, decimal>> GetPostedQtyByBomLineAsync(
        long workOrderId,
        CancellationToken cancellationToken = default);

    /// <summary>插入领料单头及明细行。</summary>
    Task InsertGraphAsync(
        WorkOrderIssue issue,
        IReadOnlyList<WorkOrderIssueLine> lines,
        CancellationToken cancellationToken = default);

    /// <summary>更新领料单头及明细行。</summary>
    Task UpdateGraphAsync(
        WorkOrderIssue issue,
        IReadOnlyList<WorkOrderIssueLine> lines,
        CancellationToken cancellationToken = default);

    /// <summary>替换草稿序列号明细。</summary>
    Task ReplaceDraftSerialsAsync(
        long issueId,
        IReadOnlyList<WorkOrderIssueSerial> serials,
        CancellationToken cancellationToken = default);

    /// <summary>替换指定行的过账序列号明细。</summary>
    Task ReplaceLineSerialsAsync(
        long issueId,
        long lineId,
        IReadOnlyList<WorkOrderIssueSerial> serials,
        CancellationToken cancellationToken = default);

    /// <summary>删除领料单头、明细行及序列号。</summary>
    Task DeleteGraphAsync(long issueId, CancellationToken cancellationToken = default);

    /// <summary>删除工单下全部草稿领料单。</summary>
    Task DeleteAllDraftsForWorkOrderAsync(long workOrderId, CancellationToken cancellationToken = default);
}
