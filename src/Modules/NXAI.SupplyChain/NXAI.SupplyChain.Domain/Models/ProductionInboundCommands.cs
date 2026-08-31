namespace NXAI.SupplyChain.Domain.Models;

public sealed class ProductionInboundCreationCommand
{
    public long WorkOrderId { get; init; }
    public long WarehouseId { get; init; }
    public long ProductId { get; init; }
    public decimal Qty { get; init; }
    public long UomId { get; init; }
    public DateTime? InboundDate { get; init; }
    public string Remark { get; init; } = string.Empty;
    public List<string> ProductSerialNos { get; init; } = [];

    public void EnsureValid()
    {
        if (WorkOrderId <= 0)
        {
            throw new InvalidOperationException("工单 Id 无效");
        }

        if (WarehouseId <= 0)
        {
            throw new InvalidOperationException("仓库 Id 无效");
        }

        if (ProductId <= 0)
        {
            throw new InvalidOperationException("产品 Id 无效");
        }

        if (Qty <= 0)
        {
            throw new InvalidOperationException("入库数量必须大于 0");
        }

        if (UomId <= 0)
        {
            throw new InvalidOperationException("单位 Id 无效");
        }
    }
}

public sealed class MaterialIssueLineCommand
{
    public long MaterialId { get; init; }
    public decimal Qty { get; init; }
    public long? BizDocLineId { get; init; }
    public List<string> SerialNos { get; init; } = [];
    /// <summary>用于错误提示，如「MAT-001 - 主板」</summary>
    public string MaterialDisplayName { get; init; } = string.Empty;
}

public sealed class MaterialIssueCommand
{
    public long WarehouseId { get; init; }
    public long BizDocId { get; init; }
    public string TransactionNoPrefix { get; init; } = string.Empty;
    /// <summary>用于错误提示，如「WH-001 - 原料仓」</summary>
    public string WarehouseDisplayName { get; init; } = string.Empty;
    public IReadOnlyList<MaterialIssueLineCommand> Lines { get; init; } = [];

    public void EnsureValid()
    {
        if (WarehouseId <= 0)
        {
            throw new InvalidOperationException("仓库 Id 无效");
        }

        if (BizDocId <= 0)
        {
            throw new InvalidOperationException("业务单据 Id 无效");
        }

        if (Lines.Count == 0)
        {
            throw new InvalidOperationException("领料明细不能为空");
        }

        if (Lines.Any(x => x.MaterialId <= 0 || x.Qty <= 0))
        {
            throw new InvalidOperationException("领料明细数量无效");
        }
    }
}
