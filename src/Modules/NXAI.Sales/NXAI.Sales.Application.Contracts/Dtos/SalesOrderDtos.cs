namespace NXAI.Sales.Application.Contracts.Dtos;

/// <summary>
/// 创建销售订单
/// </summary>
public class SalesOrderCreationDto
{
    /// <summary>幂等键（客户端生成，重复提交返回同一订单）</summary>
    public string IdempotencyKey { get; set; } = string.Empty;
    /// <summary>服务区域 Id（必填）</summary>
    public long ServiceRegionId { get; set; }
    /// <summary>商业客户 Id（→ md_customer，B 端建单时填写）</summary>
    public long? CustomerId { get; set; }
    /// <summary>下单日期（默认当天）</summary>
    public DateTime? OrderDate { get; set; }
    /// <summary>渠道类型（1=线下，2=电商，3=小程序，4=代理）</summary>
    public int ChannelType { get; set; } = (int)Enums.SalesOrderChannelType.Offline;
    /// <summary>渠道来源说明</summary>
    public string ChannelSource { get; set; } = string.Empty;
    /// <summary>外部订单号</summary>
    public string ExternalOrderNo { get; set; } = string.Empty;
    /// <summary>配送方式（1=快递，2=非快递）</summary>
    public int DeliveryMode { get; set; } = (int)Enums.SalesOrderDeliveryMode.Express;
    /// <summary>收货人姓名</summary>
    public string ConsigneeName { get; set; } = string.Empty;
    /// <summary>收货人手机</summary>
    public string ConsigneeMobile { get; set; } = string.Empty;
    /// <summary>收货地区编码</summary>
    public string ConsigneeRegionCode { get; set; } = string.Empty;
    /// <summary>收货详细地址</summary>
    public string ConsigneeAddress { get; set; } = string.Empty;
    /// <summary>币种（默认 CNY）</summary>
    public string Currency { get; set; } = "CNY";
    /// <summary>备注</summary>
    public string Remark { get; set; } = string.Empty;
    /// <summary>销售套装行</summary>
    public List<SalesOrderKitDto> Kits { get; set; } = [];
    /// <summary>明细单价（按套装+BOM 行或已有明细 Id 匹配）</summary>
    public List<SalesOrderLinePriceDto> LinePrices { get; set; } = [];
}

/// <summary>
/// 更新销售订单
/// </summary>
public class SalesOrderUpdationDto
{
    /// <summary>服务区域 Id</summary>
    public long ServiceRegionId { get; set; }
    /// <summary>商业客户 Id（→ md_customer）</summary>
    public long? CustomerId { get; set; }
    /// <summary>渠道类型</summary>
    public int ChannelType { get; set; } = (int)Enums.SalesOrderChannelType.Offline;
    /// <summary>渠道来源说明</summary>
    public string ChannelSource { get; set; } = string.Empty;
    /// <summary>外部订单号</summary>
    public string ExternalOrderNo { get; set; } = string.Empty;
    /// <summary>配送方式</summary>
    public int DeliveryMode { get; set; } = (int)Enums.SalesOrderDeliveryMode.Express;
    /// <summary>收货人姓名</summary>
    public string ConsigneeName { get; set; } = string.Empty;
    /// <summary>收货人手机</summary>
    public string ConsigneeMobile { get; set; } = string.Empty;
    /// <summary>收货地区编码</summary>
    public string ConsigneeRegionCode { get; set; } = string.Empty;
    /// <summary>收货详细地址</summary>
    public string ConsigneeAddress { get; set; } = string.Empty;
    /// <summary>币种</summary>
    public string Currency { get; set; } = "CNY";
    /// <summary>备注</summary>
    public string Remark { get; set; } = string.Empty;
    /// <summary>销售套装行（草稿可改）</summary>
    public List<SalesOrderKitDto> Kits { get; set; } = [];
    /// <summary>明细单价</summary>
    public List<SalesOrderLinePriceDto> LinePrices { get; set; } = [];
}

/// <summary>
/// 销售订单套装行
/// </summary>
public class SalesOrderKitDto
{
    /// <summary>套装行 Id（响应/已确认单只读）</summary>
    public long Id { get; set; }
    /// <summary>套装行号</summary>
    public int KitLineNo { get; set; }
    /// <summary>销售套装 BOM Id</summary>
    public long SalesKitBomId { get; set; }
    /// <summary>套装数量</summary>
    public decimal KitQty { get; set; }
    /// <summary>套装编码快照</summary>
    public string SalesKitBomCode { get; set; } = string.Empty;
    /// <summary>套装名称快照</summary>
    public string SalesKitBomName { get; set; } = string.Empty;
    /// <summary>套装版本快照</summary>
    public string SalesKitBomVersion { get; set; } = string.Empty;
}

/// <summary>
/// 销售明细单价（创建/更新时提交）
/// </summary>
public class SalesOrderLinePriceDto
{
    /// <summary>已有明细 Id（已确认单必填）</summary>
    public long Id { get; set; }
    /// <summary>套装行 Id（草稿可选）</summary>
    public long SalesOrderKitId { get; set; }
    /// <summary>销售套装 BOM Id（草稿匹配用）</summary>
    public long SalesKitBomId { get; set; }
    /// <summary>BOM 明细 Id</summary>
    public long BomLineId { get; set; }
    /// <summary>单价</summary>
    public decimal UnitPrice { get; set; }
}

/// <summary>
/// 销售订单详情
/// </summary>
[Serializable]
public class SalesOrderDto
{
    /// <summary>主键</summary>
    public long Id { get; set; }
    /// <summary>订单号</summary>
    public string OrderNo { get; set; } = string.Empty;
    /// <summary>服务区域 Id</summary>
    public long ServiceRegionId { get; set; }
    /// <summary>商业客户 Id（→ md_customer）</summary>
    public long? CustomerId { get; set; }
    /// <summary>下单日期</summary>
    public DateTime OrderDate { get; set; }
    /// <summary>订单状态（1=草稿，2=已确认，3=部分发货，4=已完成）</summary>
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
    /// <summary>币种</summary>
    public string Currency { get; set; } = "CNY";
    /// <summary>订单总金额</summary>
    public decimal TotalAmount { get; set; }
    /// <summary>备注</summary>
    public string Remark { get; set; } = string.Empty;
    /// <summary>销售套装行</summary>
    public List<SalesOrderKitDto> Kits { get; set; } = [];
    /// <summary>订单明细行</summary>
    public List<SalesOrderLineDto> Lines { get; set; } = [];
}

/// <summary>
/// 销售订单明细
/// </summary>
[Serializable]
public class SalesOrderLineDto
{
    /// <summary>明细行主键</summary>
    public long Id { get; set; }
    /// <summary>来源套装行 Id</summary>
    public long? SalesOrderKitId { get; set; }
    /// <summary>来源 BOM 明细 Id</summary>
    public long? BomLineId { get; set; }
    /// <summary>行号</summary>
    public int LineNo { get; set; }
    /// <summary>产品 Id</summary>
    public long ProductId { get; set; }
    /// <summary>产品编码</summary>
    public string ProductCode { get; set; } = string.Empty;
    /// <summary>产品名称</summary>
    public string ProductName { get; set; } = string.Empty;
    /// <summary>订购数量</summary>
    public decimal Qty { get; set; }
    /// <summary>计量单位 Id</summary>
    public long UomId { get; set; }
    /// <summary>单位符号</summary>
    public string UomSymbol { get; set; } = string.Empty;
    /// <summary>单位名称</summary>
    public string UomName { get; set; } = string.Empty;
    /// <summary>单价</summary>
    public decimal UnitPrice { get; set; }
    /// <summary>行金额</summary>
    public decimal LineAmount { get; set; }
    /// <summary>已发货数量</summary>
    public decimal ShippedQty { get; set; }
    /// <summary>行备注</summary>
    public string Remark { get; set; } = string.Empty;
}

/// <summary>
/// 销售订单查询
/// </summary>
public class SalesOrderSearchDto : SearchPagedDto
{
    /// <summary>订单状态筛选</summary>
    public int? Status { get; set; }
}
