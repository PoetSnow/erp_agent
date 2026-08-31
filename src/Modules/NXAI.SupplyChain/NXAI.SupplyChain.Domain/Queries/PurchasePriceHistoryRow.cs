namespace NXAI.SupplyChain.Domain.Queries;

/// <summary>采购历史价查询行（领域查询结果，不含供应商名称）。</summary>
public sealed class PurchasePriceHistoryRow
{
    public long PurchaseOrderId { get; init; }
    public string OrderNo { get; init; } = string.Empty;
    public long SupplierId { get; init; }
    public DateTime OrderDate { get; init; }
    public int Status { get; init; }
    public int LineType { get; init; }
    public long? MaterialId { get; init; }
    public long? ProductId { get; init; }
    public decimal Qty { get; init; }
    public decimal? UnitPrice { get; init; }
}
