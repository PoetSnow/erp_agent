namespace NXAI.SupplyChain.Domain.Models;

public sealed class FulfillmentSalesOrderSnapshot
{
    public long Id { get; init; }
    public string OrderNo { get; init; } = string.Empty;
    public long? ServiceRegionId { get; init; }
    public long? CustomerId { get; init; }
    public int Status { get; init; }
    public int ChannelType { get; init; }
    public string ChannelSource { get; init; } = string.Empty;
    public string ExternalOrderNo { get; init; } = string.Empty;
    public int DeliveryMode { get; init; }
    public string ConsigneeName { get; init; } = string.Empty;
    public string ConsigneeMobile { get; init; } = string.Empty;
    public string ConsigneeRegionCode { get; init; } = string.Empty;
    public string ConsigneeAddress { get; init; } = string.Empty;
    public IReadOnlyList<FulfillmentSalesOrderLineSnapshot> Lines { get; init; } = [];
}

public sealed class FulfillmentSalesOrderLineSnapshot
{
    public long Id { get; init; }
    public long? SalesOrderKitId { get; init; }
    public string SalesKitBomCode { get; init; } = string.Empty;
    public string SalesKitBomName { get; init; } = string.Empty;
    public decimal KitQty { get; init; }
    public long ProductId { get; init; }
    public string ProductCode { get; init; } = string.Empty;
    public string ProductName { get; init; } = string.Empty;
    public decimal Qty { get; init; }
    public decimal ShippedQty { get; init; }
    public long UomId { get; init; }
    public string UomSymbol { get; init; } = string.Empty;
    public bool IsSerialManaged { get; init; }
}
