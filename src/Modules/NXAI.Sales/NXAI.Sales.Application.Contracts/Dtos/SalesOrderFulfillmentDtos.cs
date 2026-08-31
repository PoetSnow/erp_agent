namespace NXAI.Sales.Application.Contracts.Dtos;

/// <summary>
/// 销售订单履约信息（供供应链出库查询）
/// </summary>
[Serializable]
public class SalesOrderFulfillmentDto
{
    /// <summary>主键</summary>
    public long Id { get; set; }
    /// <summary>订单号</summary>
    public string OrderNo { get; set; } = string.Empty;
    /// <summary>服务区域 Id</summary>
    public long ServiceRegionId { get; set; }
    /// <summary>商业客户 Id（→ md_customer）</summary>
    public long? CustomerId { get; set; }
    /// <summary>订单状态</summary>
    public int Status { get; set; }
    /// <summary>渠道类型</summary>
    public int ChannelType { get; set; }
    /// <summary>渠道来源说明</summary>
    public string ChannelSource { get; set; } = string.Empty;
    /// <summary>外部订单号</summary>
    public string ExternalOrderNo { get; set; } = string.Empty;
    /// <summary>配送方式</summary>
    public int DeliveryMode { get; set; }
    /// <summary>收货人姓名</summary>
    public string ConsigneeName { get; set; } = string.Empty;
    /// <summary>收货人手机</summary>
    public string ConsigneeMobile { get; set; } = string.Empty;
    /// <summary>收货地区编码</summary>
    public string ConsigneeRegionCode { get; set; } = string.Empty;
    /// <summary>收货详细地址</summary>
    public string ConsigneeAddress { get; set; } = string.Empty;
    /// <summary>销售套装行</summary>
    public List<SalesOrderFulfillmentKitDto> Kits { get; set; } = [];
    /// <summary>订单明细行</summary>
    public List<SalesOrderFulfillmentLineDto> Lines { get; set; } = [];
}

/// <summary>
/// 销售订单履约套装行
/// </summary>
[Serializable]
public class SalesOrderFulfillmentKitDto
{
    /// <summary>套装行 Id</summary>
    public long Id { get; set; }
    /// <summary>套装行号</summary>
    public int KitLineNo { get; set; }
    /// <summary>套装编码快照</summary>
    public string SalesKitBomCode { get; set; } = string.Empty;
    /// <summary>套装名称快照</summary>
    public string SalesKitBomName { get; set; } = string.Empty;
    /// <summary>套装数量</summary>
    public decimal KitQty { get; set; }
}

/// <summary>
/// 销售订单履约明细行
/// </summary>
[Serializable]
public class SalesOrderFulfillmentLineDto
{
    /// <summary>明细行主键</summary>
    public long Id { get; set; }
    /// <summary>来源套装行 Id</summary>
    public long? SalesOrderKitId { get; set; }
    /// <summary>套装编码快照</summary>
    public string SalesKitBomCode { get; set; } = string.Empty;
    /// <summary>套装名称快照</summary>
    public string SalesKitBomName { get; set; } = string.Empty;
    /// <summary>套装数量</summary>
    public decimal KitQty { get; set; }
    /// <summary>产品 Id</summary>
    public long ProductId { get; set; }
    /// <summary>产品编码</summary>
    public string ProductCode { get; set; } = string.Empty;
    /// <summary>产品名称</summary>
    public string ProductName { get; set; } = string.Empty;
    /// <summary>订购数量</summary>
    public decimal Qty { get; set; }
    /// <summary>已发货数量</summary>
    public decimal ShippedQty { get; set; }
    /// <summary>计量单位 Id</summary>
    public long UomId { get; set; }
    /// <summary>单位符号</summary>
    public string UomSymbol { get; set; } = string.Empty;
    /// <summary>是否序列号管理</summary>
    public bool IsSerialManaged { get; set; }
}
