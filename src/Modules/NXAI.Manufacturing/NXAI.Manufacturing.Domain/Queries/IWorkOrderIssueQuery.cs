using NXAI.Manufacturing.Domain.Aggregates;

namespace NXAI.Manufacturing.Domain.Queries;

/// <summary>
/// 领料单查询 Port：分页搜索与列表展示，不含写库语义。
/// </summary>
public interface IWorkOrderIssueQuery
{
    /// <summary>按条件分页搜索领料单。</summary>
    Task<PagedResult<WorkOrderIssue>> SearchAsync(
        WorkOrderIssueSearchCriteria criteria,
        CancellationToken cancellationToken = default);
}
