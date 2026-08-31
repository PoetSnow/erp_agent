using NXAI.Infra.IdGenerater.Yitter;
using NXAI.Infra.Repository;
using NXAI.Manufacturing.Domain.Constants;
using NXAI.Manufacturing.Domain.Exceptions;
using NXAI.Manufacturing.Domain.Models;
using NXAI.Manufacturing.Domain.Rules;

namespace NXAI.Manufacturing.Domain.Aggregates;

/// <summary>
/// 生产工单聚合根（同时作为 EF 实体持久化）。
/// </summary>
public class WorkOrder : EfFullAuditEntity, ISoftDelete
{
    public const int StatusDraft = WorkOrderStatuses.Draft;
    public const int StatusReleased = WorkOrderStatuses.Released;
    public const int StatusInProgress = WorkOrderStatuses.InProgress;
    public const int StatusCompleted = WorkOrderStatuses.Completed;
    public const int StatusClosed = WorkOrderStatuses.Closed;
    public const int StatusCancelled = WorkOrderStatuses.Cancelled;

    /// <summary>工单号最大长度。</summary>
    public static readonly int WorkOrderNo_MaxLength = 32;
    /// <summary>备注最大长度。</summary>
    public static readonly int Remark_MaxLength = 512;

    /// <summary>工单号。</summary>
    public string WorkOrderNo { get; set; } = string.Empty;

    /// <summary>状态（见 <see cref="WorkOrderStatuses"/>）。</summary>
    public int Status { get; set; }

    /// <summary>生产成品 Id（→ pd_product）。</summary>
    public long FinishedProductId { get; set; }

    /// <summary>生产 BOM Id（→ pd_bom）。</summary>
    public long BomId { get; set; }

    /// <summary>计划产量。</summary>
    public decimal PlannedQty { get; set; }

    /// <summary>已完工入库累计数量。</summary>
    public decimal CompletedQty { get; set; }

    /// <summary>默认领料仓库（→ md_warehouse）。</summary>
    public long IssueWarehouseId { get; set; }

    /// <summary>默认成品入库仓库（→ md_warehouse）。</summary>
    public long ReceiptWarehouseId { get; set; }

    /// <summary>计划开工日期。</summary>
    public DateTime? PlannedStartDate { get; set; }

    /// <summary>计划完工日期。</summary>
    public DateTime? PlannedEndDate { get; set; }

    /// <summary>实际开工时间。</summary>
    public DateTime? ActualStartTime { get; set; }

    /// <summary>实际完工时间。</summary>
    public DateTime? ActualEndTime { get; set; }

    /// <summary>备注。</summary>
    public string Remark { get; set; } = string.Empty;

    /// <summary>软删除。</summary>
    public bool IsDeleted { get; set; }

    /// <summary>
    /// 创建草稿工单。
    /// </summary>
    /// <param name="command">创建命令（含计划产量等字段）。</param>
    /// <param name="workOrderNo">工单号；为空时自动生成。</param>
    public static WorkOrder Create(WorkOrderCreationCommand command, string? workOrderNo = null)
    {
        command.EnsureValid();

        var resolvedNo = string.IsNullOrWhiteSpace(workOrderNo)
            ? $"WO{DateTime.Now:yyyyMMddHHmmss}"
            : workOrderNo.Trim();

        return new WorkOrder
        {
            Id = IdGenerater.GetNextId(),
            WorkOrderNo = resolvedNo,
            Status = StatusDraft,
            FinishedProductId = command.FinishedProductId,
            BomId = command.BomId,
            PlannedQty = command.PlannedQty,
            CompletedQty = 0,
            IssueWarehouseId = command.IssueWarehouseId,
            ReceiptWarehouseId = command.ReceiptWarehouseId,
            PlannedStartDate = command.PlannedStartDate,
            PlannedEndDate = command.PlannedEndDate,
            Remark = command.Remark ?? string.Empty,
        };
    }

    /// <summary>修改草稿工单头信息。</summary>
    public void UpdateDraft(WorkOrderUpdateCommand command)
    {
        EnsureDraft();
        command.EnsureValid();

        WorkOrderNo = command.WorkOrderNo.Trim();
        FinishedProductId = command.FinishedProductId;
        BomId = command.BomId;
        PlannedQty = command.PlannedQty;
        IssueWarehouseId = command.IssueWarehouseId;
        ReceiptWarehouseId = command.ReceiptWarehouseId;
        PlannedStartDate = command.PlannedStartDate;
        PlannedEndDate = command.PlannedEndDate;
        Remark = command.Remark ?? string.Empty;
    }

    /// <summary>下达草稿工单。</summary>
    public void Release()
    {
        if (Status != StatusDraft)
        {
            throw new WorkOrderDomainException("仅草稿工单可下达");
        }

        Status = StatusReleased;
    }

    /// <summary>
    /// 作废工单（草稿或已下达，且无领料/入库/Unit 等关联事实）。
    /// </summary>
    /// <param name="context">跨聚合事实，由 Application 经仓储加载。</param>
    public void Cancel(WorkOrderCancelContext context)
    {
        WorkOrderLifecycleRules.EnsureCanCancel(this, context);
        Status = StatusCancelled;
    }

    /// <summary>领料过账后将工单标记为生产中。</summary>
    public void MarkInProgress()
    {
        Status = StatusInProgress;
        ActualStartTime ??= DateTime.Now;
    }

    /// <summary>校验工单是否允许创建领料单。</summary>
    public void EnsureCanIssue()
    {
        if (Status is not StatusReleased and not StatusInProgress)
        {
            throw new WorkOrderIssueDomainException("仅已下达或生产中的工单可领料");
        }
    }

    /// <summary>记录成品 Unit 批量入库，累计完工数量并在达计划产量时完工。</summary>
    /// <param name="inboundQty">本次入库 Unit 数量。</param>
    public void RecordProductionInbound(decimal inboundQty)
    {
        if (inboundQty <= 0)
        {
            throw new WorkOrderDomainException("入库数量必须大于 0");
        }

        CompletedQty += inboundQty;
        if (CompletedQty >= PlannedQty)
        {
            Status = StatusCompleted;
            ActualEndTime = DateTime.Now;
        }
    }

    /// <summary>校验工单处于草稿状态。</summary>
    private void EnsureDraft()
    {
        if (Status != StatusDraft)
        {
            throw new WorkOrderDomainException("仅草稿工单可修改");
        }
    }
}
