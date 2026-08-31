using NXAI.Manufacturing.Domain.Aggregates;
using NXAI.Manufacturing.Domain.Constants;
using NXAI.Manufacturing.Domain.Exceptions;
using NXAI.Manufacturing.Domain.Models;

namespace NXAI.Manufacturing.Domain.Rules;

/// <summary>
/// 工单生命周期规则：纯函数，不发起 I/O。
/// </summary>
public static class WorkOrderLifecycleRules
{
    /// <summary>校验工单是否允许作废（结合跨聚合事实上下文）。</summary>
    public static void EnsureCanCancel(WorkOrder workOrder, WorkOrderCancelContext context)
    {
        if (workOrder.Status == WorkOrderStatuses.Cancelled)
        {
            throw new WorkOrderDomainException("工单已作废");
        }

        if (workOrder.Status is WorkOrderStatuses.Completed or WorkOrderStatuses.Closed)
        {
            throw new WorkOrderDomainException("已完工或已关闭的工单不可作废");
        }

        if (workOrder.Status == WorkOrderStatuses.InProgress)
        {
            throw new WorkOrderDomainException("生产中的工单不可作废，请先处理退料或完工");
        }

        if (workOrder.Status is not WorkOrderStatuses.Draft and not WorkOrderStatuses.Released)
        {
            throw new WorkOrderDomainException("当前状态不可作废");
        }

        if (workOrder.CompletedQty > 0)
        {
            throw new WorkOrderDomainException("已有完工入库记录，不可作废");
        }

        if (context.HasPostedIssues)
        {
            throw new WorkOrderDomainException("已有领料过账记录，不可作废");
        }

        if (context.HasPostedReceipts)
        {
            throw new WorkOrderDomainException("已有完工过账记录，不可作废");
        }

        if (context.HasProductUnits)
        {
            throw new WorkOrderDomainException("已创建产线 Unit，不可作废");
        }
    }
}
