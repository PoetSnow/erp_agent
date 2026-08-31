namespace NXAI.Manufacturing.Domain.Models;

/// <summary>
/// 工单作废前置上下文：由 Application 经仓储加载关联事实，供聚合根 <see cref="Aggregates.WorkOrder.Cancel"/> 校验。
/// </summary>
public sealed class WorkOrderCancelContext
{
    /// <summary>是否存在已过账的领料单。</summary>
    public bool HasPostedIssues { get; init; }

    /// <summary>是否存在已过账的完工入库单（legacy 路径）。</summary>
    public bool HasPostedReceipts { get; init; }

    /// <summary>是否已创建产线 Unit。</summary>
    public bool HasProductUnits { get; init; }
}
