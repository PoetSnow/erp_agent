namespace NXAI.SupplyChain.Application.Contracts.Dtos.StockOutbound;

/// <summary>
/// 创建销售出库单
/// </summary>
public class SalesOutboundCreationDto
{
    /// <summary>销售订单 Id</summary>
    public long SalesOrderId { get; set; }
    /// <summary>出库仓库 Id</summary>
    public long WarehouseId { get; set; }
    /// <summary>出库日期</summary>
    public DateTime? OutboundDate { get; set; }
    /// <summary>备注</summary>
    public string Remark { get; set; } = string.Empty;
    /// <summary>出库明细行</summary>
    public List<SalesOutboundLineCreationDto> Lines { get; set; } = [];
}

/// <summary>
/// 销售出库明细行
/// </summary>
public class SalesOutboundLineCreationDto
{
    /// <summary>销售订单明细行 Id</summary>
    public long SalesOrderLineId { get; set; }
    /// <summary>产品 Id</summary>
    public long ProductId { get; set; }
    /// <summary>出库数量</summary>
    public decimal Qty { get; set; }
    /// <summary>计量单位 Id</summary>
    public long UomId { get; set; }
    /// <summary>产品序列号列表（序列号管理产品必填）</summary>
    public List<string> ProductSerialNos { get; set; } = [];
    /// <summary>行备注</summary>
    public string Remark { get; set; } = string.Empty;
}

/// <summary>
/// 出库单详情
/// </summary>
[Serializable]
public class StockOutboundDto
{
    /// <summary>主键</summary>
    public long Id { get; set; }
    /// <summary>出库单号</summary>
    public string OutboundNo { get; set; } = string.Empty;
    /// <summary>出库类型</summary>
    public int OutboundType { get; set; }
    /// <summary>状态</summary>
    public int Status { get; set; }
    /// <summary>出库仓库 Id</summary>
    public long WarehouseId { get; set; }
    /// <summary>销售订单 Id</summary>
    public long? SalesOrderId { get; set; }
    /// <summary>商业客户 Id（→ md_customer）</summary>
    public long? CustomerId { get; set; }
    /// <summary>销售订单号</summary>
    public string SalesOrderNo { get; set; } = string.Empty;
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
    /// <summary>出库日期</summary>
    public DateTime OutboundDate { get; set; }
    /// <summary>过账时间</summary>
    public DateTime? PostedTime { get; set; }
    /// <summary>备注</summary>
    public string Remark { get; set; } = string.Empty;
    /// <summary>出库明细行</summary>
    public List<StockOutboundLineDto> Lines { get; set; } = [];
}

/// <summary>
/// 出库明细行
/// </summary>
[Serializable]
public class StockOutboundLineDto
{
    /// <summary>明细行主键</summary>
    public long Id { get; set; }
    /// <summary>行号</summary>
    public int LineNo { get; set; }
    /// <summary>销售订单明细行 Id</summary>
    public long? SalesOrderLineId { get; set; }
    /// <summary>销售套装行 Id</summary>
    public long? SalesOrderKitId { get; set; }
    /// <summary>销售套装编码快照</summary>
    public string SalesKitBomCode { get; set; } = string.Empty;
    /// <summary>销售套装名称快照</summary>
    public string SalesKitBomName { get; set; } = string.Empty;
    /// <summary>套装数量快照</summary>
    public decimal KitQty { get; set; }
    /// <summary>产品 Id</summary>
    public long ProductId { get; set; }
    /// <summary>产品编码快照</summary>
    public string ProductCode { get; set; } = string.Empty;
    /// <summary>产品名称快照</summary>
    public string ProductName { get; set; } = string.Empty;
    /// <summary>出库数量</summary>
    public decimal Qty { get; set; }
    /// <summary>计量单位 Id</summary>
    public long UomId { get; set; }
    /// <summary>单位符号快照</summary>
    public string UomSymbol { get; set; } = string.Empty;
    /// <summary>是否序列号管理（快照）</summary>
    public bool IsSerialManaged { get; set; }
    /// <summary>产品序列号列表</summary>
    public List<string> ProductSerialNos { get; set; } = [];
    /// <summary>行备注</summary>
    public string Remark { get; set; } = string.Empty;
}

/// <summary>
/// 出库单查询
/// </summary>
public class StockOutboundSearchDto : SearchPagedDto
{
    /// <summary>状态筛选</summary>
    public int? Status { get; set; }
    /// <summary>销售订单 Id 筛选</summary>
    public long? SalesOrderId { get; set; }
}

/// <summary>
/// 创建出库前拉取的履约明细（供应链域，不依赖销售订单读权限）
/// </summary>
[Serializable]
public class StockOutboundFulfillmentDto
{
    /// <summary>销售订单 Id</summary>
    public long SalesOrderId { get; set; }
    /// <summary>商业客户 Id（→ md_customer）</summary>
    public long? CustomerId { get; set; }
    /// <summary>销售订单号</summary>
    public string SalesOrderNo { get; set; } = string.Empty;
    /// <summary>配送方式</summary>
    public int DeliveryMode { get; set; }
    /// <summary>收货人姓名</summary>
    public string ConsigneeName { get; set; } = string.Empty;
    /// <summary>收货人手机</summary>
    public string ConsigneeMobile { get; set; } = string.Empty;
    /// <summary>收货详细地址</summary>
    public string ConsigneeAddress { get; set; } = string.Empty;
    /// <summary>可出库明细（含套装/品名快照）</summary>
    public List<StockOutboundFulfillmentLineDto> Lines { get; set; } = [];
}

/// <summary>
/// 出库履约明细行
/// </summary>
[Serializable]
public class StockOutboundFulfillmentLineDto
{
    /// <summary>销售订单明细行 Id</summary>
    public long SalesOrderLineId { get; set; }
    /// <summary>销售套装行 Id</summary>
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
