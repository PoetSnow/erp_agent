namespace NXAI.SupplyChain.Domain.Models;

public sealed class PurchaseReturnCreationCommand
{
    public long PurchaseOrderId { get; init; }
    public long WarehouseId { get; init; }
    public DateTime? ReturnDate { get; init; }
    public string Remark { get; init; } = string.Empty;
    public List<PurchaseReturnLineCommand> Lines { get; init; } = [];

    public IReadOnlyDictionary<long, MaterialRef> MaterialLabels { get; set; } = new Dictionary<long, MaterialRef>();

    public void EnsureValid()
    {
        if (PurchaseOrderId <= 0)
        {
            throw new Exceptions.PurchaseReturnDomainException("采购单 Id 无效");
        }

        if (WarehouseId <= 0)
        {
            throw new Exceptions.PurchaseReturnDomainException("仓库 Id 无效");
        }

        if (Lines.Count == 0)
        {
            throw new Exceptions.PurchaseReturnDomainException("退货明细不能为空");
        }
    }
}

public sealed class PurchaseReturnLineCommand
{
    public long PurchaseOrderLineId { get; init; }
    public decimal Qty { get; init; }
    public List<string> SerialNos { get; init; } = [];
    public string Remark { get; init; } = string.Empty;
}

public sealed class SalesOutboundCreationCommand
{
    public long SalesOrderId { get; init; }
    public long WarehouseId { get; init; }
    public DateTime? OutboundDate { get; init; }
    public string Remark { get; init; } = string.Empty;
    public List<SalesOutboundLineCommand> Lines { get; init; } = [];

    /// <summary>Application 加载的销售单履约快照。</summary>
    public FulfillmentSalesOrderSnapshot? SalesOrder { get; set; }

    public IReadOnlyDictionary<long, ProductRef> ProductLabels { get; set; } = new Dictionary<long, ProductRef>();

    public void EnsureValid()
    {
        if (SalesOrderId <= 0)
        {
            throw new Exceptions.StockOutboundDomainException("销售单 Id 无效");
        }

        if (WarehouseId <= 0)
        {
            throw new Exceptions.StockOutboundDomainException("仓库 Id 无效");
        }

        if (Lines.Count == 0)
        {
            throw new Exceptions.StockOutboundDomainException("出库明细不能为空");
        }
    }
}

public sealed class SalesOutboundLineCommand
{
    public long SalesOrderLineId { get; init; }
    public long ProductId { get; init; }
    public decimal Qty { get; init; }
    public long UomId { get; init; }
    public List<string> ProductSerialNos { get; init; } = [];
    public string Remark { get; init; } = string.Empty;
}
