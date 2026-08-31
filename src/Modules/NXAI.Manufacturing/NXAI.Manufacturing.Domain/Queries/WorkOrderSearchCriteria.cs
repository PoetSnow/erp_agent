namespace NXAI.Manufacturing.Domain.Queries;

/// <summary>
/// 生产工单分页搜索条件。
/// </summary>
public sealed class WorkOrderSearchCriteria : PagedQueryCriteria
{
    /// <summary>关键字（工单号前缀，可选）。</summary>
    public string? Keywords { get; init; }
}
