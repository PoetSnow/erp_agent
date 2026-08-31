using NXAI.Manufacturing.Domain.Aggregates;

namespace NXAI.Manufacturing.Domain.Queries;

/// <summary>
/// 生产工单查询 Port：分页搜索与列表展示，不含写库语义。
/// </summary>
public interface IWorkOrderQuery
{
    /// <summary>按条件分页搜索生产工单。</summary>
    Task<PagedResult<WorkOrder>> SearchAsync(
        WorkOrderSearchCriteria criteria,
        CancellationToken cancellationToken = default);
}
