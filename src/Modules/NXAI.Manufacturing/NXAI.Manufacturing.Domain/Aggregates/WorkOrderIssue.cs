using NXAI.Infra.IdGenerater.Yitter;
using NXAI.Infra.Repository;
using NXAI.Manufacturing.Domain.Constants;
using NXAI.Manufacturing.Domain.Entities;
using NXAI.Manufacturing.Domain.Exceptions;
using NXAI.Manufacturing.Domain.Models;
using NXAI.Manufacturing.Domain.Rules;

namespace NXAI.Manufacturing.Domain.Aggregates;

/// <summary>
/// 生产领料单聚合根（同时作为 EF 实体持久化）。
/// </summary>
public class WorkOrderIssue : EfFullAuditEntity, ISoftDelete
{
    public const int StatusDraft = WorkOrderIssueStatuses.Draft;
    public const int StatusPosted = WorkOrderIssueStatuses.Posted;

    /// <summary>领料单号最大长度。</summary>
    public static readonly int IssueNo_MaxLength = 32;
    /// <summary>备注最大长度。</summary>
    public static readonly int Remark_MaxLength = 512;

    /// <summary>领料单号。</summary>
    public string IssueNo { get; set; } = string.Empty;

    /// <summary>生产工单 Id。</summary>
    public long WorkOrderId { get; set; }

    /// <summary>状态（见 <see cref="WorkOrderIssueStatuses"/>）。</summary>
    public int Status { get; set; }

    /// <summary>发料仓库 Id。</summary>
    public long WarehouseId { get; set; }

    /// <summary>领料日期。</summary>
    public DateTime IssueDate { get; set; }

    /// <summary>过账时间。</summary>
    public DateTime? PostedTime { get; set; }

    /// <summary>备注。</summary>
    public string Remark { get; set; } = string.Empty;

    /// <summary>软删除。</summary>
    public bool IsDeleted { get; set; }

    /// <summary>
    /// 创建草稿领料单及明细行。
    /// </summary>
    public static WorkOrderIssueDraftResult CreateDraft(
        WorkOrderIssueCreationCommand command,
        WorkOrder workOrder,
        IReadOnlyDictionary<long, decimal> postedQtyByBomLine,
        bool hasDraftIssue)
    {
        WorkOrderIssueRules.EnsureWorkOrderCanIssue(workOrder.Status);

        if (hasDraftIssue)
        {
            throw new WorkOrderIssueDomainException("该工单已有草稿领料单，请先在领料单页面处理");
        }

        var issue = new WorkOrderIssue
        {
            Id = IdGenerater.GetNextId(),
            IssueNo = $"WI{DateTime.Now:yyyyMMddHHmmss}",
            WorkOrderId = workOrder.Id,
            Status = StatusDraft,
            WarehouseId = workOrder.IssueWarehouseId,
            IssueDate = command.IssueDate ?? DateTime.Now,
            Remark = command.Remark ?? string.Empty,
        };

        var lines = WorkOrderIssueRules.BuildDraftLines(issue.Id, workOrder, command.BomLines, postedQtyByBomLine);
        return new WorkOrderIssueDraftResult { Issue = issue, Lines = lines };
    }

    /// <summary>更新草稿明细与备注。</summary>
    public (IReadOnlyList<WorkOrderIssueLine> ActiveLines, Dictionary<long, List<string>> SerialByLine) UpdateDraft(
        IList<WorkOrderIssueLine> lines,
        WorkOrderIssueUpdateCommand command,
        IReadOnlyDictionary<long, decimal> postedQtyByBomLine) =>
        WorkOrderIssueRules.ApplyDraftUpdate(this, lines, command, postedQtyByBomLine);

    /// <summary>作废草稿领料单（调用方负责删除图）。</summary>
    public void CancelDraft() => WorkOrderIssueRules.EnsureDraftForCancel(this);

    /// <summary>应用过账数量并校验，返回活跃行与序列号映射。</summary>
    public (IReadOnlyList<WorkOrderIssueLine> ActiveLines, Dictionary<long, List<string>> SerialByLine) PreparePost(
        IList<WorkOrderIssueLine> lines,
        WorkOrderIssuePostCommand command,
        IReadOnlyDictionary<long, decimal> postedQtyByBomLine,
        IReadOnlyDictionary<long, List<string>> savedSerialByLine) =>
        WorkOrderIssueRules.ApplyPostUpdate(this, lines, command, postedQtyByBomLine, savedSerialByLine);

    /// <summary>标记领料单已过账。</summary>
    public void MarkPosted()
    {
        WorkOrderIssueRules.EnsureDraftForPost(this);
        Status = StatusPosted;
        PostedTime = DateTime.Now;
    }
}
