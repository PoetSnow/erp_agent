namespace NXAI.Manufacturing.Domain.Queries;

/// <summary>
/// 领料单分页搜索条件。
/// </summary>
public sealed class WorkOrderIssueSearchCriteria : PagedQueryCriteria
{
    /// <summary>领料单状态（可选）。</summary>
    public int? Status { get; init; }

    /// <summary>生产工单 Id（可选）。</summary>
    public long? WorkOrderId { get; init; }

    /// <summary>关键字（领料单号前缀，可选）。</summary>
    public string? Keywords { get; init; }
}
