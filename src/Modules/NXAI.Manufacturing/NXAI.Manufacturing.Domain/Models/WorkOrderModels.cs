using NXAI.Manufacturing.Domain.Aggregates;
using NXAI.Manufacturing.Domain.Entities;

namespace NXAI.Manufacturing.Domain.Models;

/// <summary>创建生产工单命令。</summary>
public class WorkOrderCreationCommand
{
    /// <summary>工单号（可为空，由聚合根自动生成）。</summary>
    public string WorkOrderNo { get; init; } = string.Empty;

    /// <summary>生产成品 Id。</summary>
    public long FinishedProductId { get; init; }

    /// <summary>生产 BOM Id。</summary>
    public long BomId { get; init; }

    /// <summary>计划产量。</summary>
    public decimal PlannedQty { get; init; }

    /// <summary>默认领料仓库 Id。</summary>
    public long IssueWarehouseId { get; init; }

    /// <summary>默认成品入库仓库 Id。</summary>
    public long ReceiptWarehouseId { get; init; }

    /// <summary>计划开工日期。</summary>
    public DateTime? PlannedStartDate { get; init; }

    /// <summary>计划完工日期。</summary>
    public DateTime? PlannedEndDate { get; init; }

    /// <summary>备注。</summary>
    public string Remark { get; init; } = string.Empty;

    /// <summary>校验命令字段不变量。</summary>
    public void EnsureValid()
    {
        if (PlannedQty <= 0)
        {
            throw new Exceptions.WorkOrderDomainException("计划产量必须大于 0");
        }
    }
}

/// <summary>修改草稿生产工单命令。</summary>
public sealed class WorkOrderUpdateCommand : WorkOrderCreationCommand;

/// <summary>创建领料单草稿命令。</summary>
public sealed class WorkOrderIssueCreationCommand
{
    /// <summary>所属工单 Id。</summary>
    public long WorkOrderId { get; init; }

    /// <summary>领料日期。</summary>
    public DateTime? IssueDate { get; init; }

    /// <summary>备注。</summary>
    public string Remark { get; init; } = string.Empty;

    /// <summary>生产 BOM 物料明细（由 Coordinator 加载）。</summary>
    public required IReadOnlyList<ManufacturingBomLineInfo> BomLines { get; init; }
}

/// <summary>更新领料单草稿命令。</summary>
public sealed class WorkOrderIssueUpdateCommand
{
    /// <summary>备注。</summary>
    public string Remark { get; init; } = string.Empty;

    /// <summary>行领料数量与序列号。</summary>
    public IReadOnlyList<WorkOrderIssueLineQtyItem> Lines { get; init; } = [];

    /// <summary>物料标签快照（由 Coordinator 加载）。</summary>
    public required IReadOnlyDictionary<long, MaterialRef> MaterialLabels { get; init; }

    /// <summary>仓库显示名（由 Coordinator 加载）。</summary>
    public required string WarehouseDisplayName { get; init; }
}

/// <summary>领料单行数量项（草稿更新）。</summary>
public sealed class WorkOrderIssueLineQtyItem
{
    /// <summary>领料明细行 Id。</summary>
    public long IssueLineId { get; init; }

    /// <summary>本次领料数量。</summary>
    public decimal IssuedQty { get; init; }

    /// <summary>序列号列表（序列号管理物料）。</summary>
    public IReadOnlyList<string> SerialNos { get; init; } = [];
}

/// <summary>领料过账命令。</summary>
public sealed class WorkOrderIssuePostCommand
{
    /// <summary>行过账数量与序列号（可覆盖草稿值）。</summary>
    public IReadOnlyList<WorkOrderIssueLinePostItem> Lines { get; init; } = [];

    /// <summary>物料标签快照。</summary>
    public required IReadOnlyDictionary<long, MaterialRef> MaterialLabels { get; init; }

    /// <summary>仓库显示名。</summary>
    public required string WarehouseDisplayName { get; init; }
}

/// <summary>领料单行过账项。</summary>
public sealed class WorkOrderIssueLinePostItem
{
    /// <summary>领料明细行 Id。</summary>
    public long IssueLineId { get; init; }

    /// <summary>过账数量（为空则取草稿数量）。</summary>
    public decimal? IssuedQty { get; init; }

    /// <summary>序列号列表。</summary>
    public IReadOnlyList<string> SerialNos { get; init; } = [];
}

/// <summary>生产 BOM 物料行快照（领料单生成用）。</summary>
public sealed class ManufacturingBomLineInfo
{
    /// <summary>BOM 明细行 Id。</summary>
    public long Id { get; init; }

    /// <summary>所属 BOM Id。</summary>
    public long BomId { get; init; }

    /// <summary>物料 Id。</summary>
    public long? MaterialId { get; init; }

    /// <summary>单位用量。</summary>
    public decimal Qty { get; init; }

    /// <summary>损耗率。</summary>
    public decimal LossRate { get; init; }

    /// <summary>计量单位 Id。</summary>
    public long UomId { get; init; }

    /// <summary>排序号。</summary>
    public int SortNo { get; init; }
}

/// <summary>领料单草稿创建结果。</summary>
public sealed class WorkOrderIssueDraftResult
{
    /// <summary>领料单头。</summary>
    public required WorkOrderIssue Issue { get; init; }

    /// <summary>领料明细行。</summary>
    public required IReadOnlyList<WorkOrderIssueLine> Lines { get; init; }
}
