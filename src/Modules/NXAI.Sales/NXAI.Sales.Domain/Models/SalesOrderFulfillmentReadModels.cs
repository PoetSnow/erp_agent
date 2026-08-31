namespace NXAI.Sales.Domain.Models;

/// <summary>
/// 销售单履约读模型（供出库查询，不含写库语义）。
/// </summary>
public sealed class SalesOrderFulfillmentReadModel
{
    /// <summary>销售单 Id。</summary>
    public long Id { get; init; }

    /// <summary>订单号。</summary>
    public string OrderNo { get; init; } = string.Empty;

    /// <summary>服务区域 Id。</summary>
    public long ServiceRegionId { get; init; }

    /// <summary>商业客户 Id。</summary>
    public long? CustomerId { get; init; }

    /// <summary>订单状态。</summary>
    public int Status { get; init; }

    /// <summary>渠道类型。</summary>
    public int ChannelType { get; init; }

    /// <summary>渠道来源。</summary>
    public string ChannelSource { get; init; } = string.Empty;

    /// <summary>外部订单号。</summary>
    public string ExternalOrderNo { get; init; } = string.Empty;

    /// <summary>配送方式。</summary>
    public int DeliveryMode { get; init; }

    /// <summary>收货人姓名。</summary>
    public string ConsigneeName { get; init; } = string.Empty;

    /// <summary>收货人手机。</summary>
    public string ConsigneeMobile { get; init; } = string.Empty;

    /// <summary>收货地区编码。</summary>
    public string ConsigneeRegionCode { get; init; } = string.Empty;

    /// <summary>收货详细地址。</summary>
    public string ConsigneeAddress { get; init; } = string.Empty;

    /// <summary>套装行。</summary>
    public IReadOnlyList<SalesOrderFulfillmentKitReadModel> Kits { get; init; } = [];

    /// <summary>明细行。</summary>
    public IReadOnlyList<SalesOrderFulfillmentLineReadModel> Lines { get; init; } = [];
}

/// <summary>履约读模型：套装行。</summary>
public sealed class SalesOrderFulfillmentKitReadModel
{
    /// <summary>套装行 Id。</summary>
    public long Id { get; init; }

    /// <summary>套装行号。</summary>
    public int KitLineNo { get; init; }

    /// <summary>套装编码快照。</summary>
    public string SalesKitBomCode { get; init; } = string.Empty;

    /// <summary>套装名称快照。</summary>
    public string SalesKitBomName { get; init; } = string.Empty;

    /// <summary>套装数量。</summary>
    public decimal KitQty { get; init; }
}

/// <summary>履约读模型：明细行。</summary>
public sealed class SalesOrderFulfillmentLineReadModel
{
    /// <summary>明细行 Id。</summary>
    public long Id { get; init; }

    /// <summary>来源套装行 Id。</summary>
    public long? SalesOrderKitId { get; init; }

    /// <summary>套装编码快照。</summary>
    public string SalesKitBomCode { get; init; } = string.Empty;

    /// <summary>套装名称快照。</summary>
    public string SalesKitBomName { get; init; } = string.Empty;

    /// <summary>套装数量。</summary>
    public decimal KitQty { get; init; }

    /// <summary>产品 Id。</summary>
    public long ProductId { get; init; }

    /// <summary>产品编码。</summary>
    public string ProductCode { get; init; } = string.Empty;

    /// <summary>产品名称。</summary>
    public string ProductName { get; init; } = string.Empty;

    /// <summary>订购数量。</summary>
    public decimal Qty { get; init; }

    /// <summary>已发货数量。</summary>
    public decimal ShippedQty { get; init; }

    /// <summary>计量单位 Id。</summary>
    public long UomId { get; init; }

    /// <summary>单位符号。</summary>
    public string UomSymbol { get; init; } = string.Empty;

    /// <summary>是否序列号管理。</summary>
    public bool IsSerialManaged { get; init; }
}
