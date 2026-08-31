namespace NXAI.SupplyChain.Domain.Models;

/// <summary>
/// 创建采购入库单命令
/// </summary>
public sealed class PurchaseInboundCreationCommand
{
    public long PurchaseOrderId { get; init; }
    public long WarehouseId { get; init; }
    public DateTime? InboundDate { get; init; }
    public string Remark { get; init; } = string.Empty;
    public List<PurchaseInboundLineCommand> Lines { get; init; } = [];

    /// <summary>Application 经 Coordinator 加载后注入，供 Aggregate 判断序列号管理。</summary>
    public IReadOnlyDictionary<long, MaterialRef> MaterialLabels { get; set; } = new Dictionary<long, MaterialRef>();

    public IReadOnlyDictionary<long, ProductRef> ProductLabels { get; set; } = new Dictionary<long, ProductRef>();

    public void EnsureValid()
    {
        if (PurchaseOrderId <= 0)
        {
            throw new Exceptions.PurchaseOrderDomainException("采购单 Id 无效");
        }

        if (WarehouseId <= 0)
        {
            throw new Exceptions.StockInboundDomainException("仓库 Id 无效");
        }

        if (Lines.Count == 0)
        {
            throw new Exceptions.StockInboundDomainException("入库明细不能为空");
        }

        foreach (var line in Lines)
        {
            line.EnsureValid();
        }
    }
}

public sealed class PurchaseInboundLineCommand
{
    public long PurchaseOrderLineId { get; init; }
    public decimal Qty { get; init; }
    public List<string> SerialNos { get; init; } = [];
    public string Remark { get; init; } = string.Empty;

    public void EnsureValid()
    {
        if (PurchaseOrderLineId <= 0)
        {
            throw new Exceptions.StockInboundDomainException("采购明细 Id 无效");
        }

        if (Qty <= 0)
        {
            throw new Exceptions.StockInboundDomainException("入库数量必须大于 0");
        }
    }
}
