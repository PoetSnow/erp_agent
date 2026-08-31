namespace NXAI.SupplyChain.Application.Contracts.Dtos.StockInbound;

/// <summary>
/// 创建采购入库单
/// </summary>
public class PurchaseInboundCreationDto
{
    /// <summary>采购订单 Id</summary>
    public long PurchaseOrderId { get; set; }
    /// <summary>入库仓库 Id</summary>
    public long WarehouseId { get; set; }
    /// <summary>入库日期</summary>
    public DateTime? InboundDate { get; set; }
    /// <summary>备注</summary>
    public string Remark { get; set; } = string.Empty;
    /// <summary>入库明细行</summary>
    public List<PurchaseInboundLineCreationDto> Lines { get; set; } = [];
}

/// <summary>
/// 采购入库明细行
/// </summary>
public class PurchaseInboundLineCreationDto
{
    /// <summary>采购订单明细行 Id</summary>
    public long PurchaseOrderLineId { get; set; }
    /// <summary>入库数量</summary>
    public decimal Qty { get; set; }
    /// <summary>序列号列表（序列号管理物料/产品必填）</summary>
    public List<string> SerialNos { get; set; } = [];
    /// <summary>行备注</summary>
    public string Remark { get; set; } = string.Empty;
}

/// <summary>
/// 入库单查询
/// </summary>
public class StockInboundSearchDto : SearchPagedDto
{
    /// <summary>状态筛选</summary>
    public int? Status { get; set; }
    /// <summary>采购订单 Id 筛选</summary>
    public long? PurchaseOrderId { get; set; }
    /// <summary>仓库 Id 筛选</summary>
    public long? WarehouseId { get; set; }
    /// <summary>入库类型筛选</summary>
    public int? InboundType { get; set; }
    /// <summary>生产工单 Id 筛选</summary>
    public long? WorkOrderId { get; set; }
}

/// <summary>
/// 入库单详情
/// </summary>
[Serializable]
public class StockInboundDto
{
    /// <summary>主键</summary>
    public long Id { get; set; }
    /// <summary>入库单号</summary>
    public string InboundNo { get; set; } = string.Empty;
    /// <summary>入库类型</summary>
    public int InboundType { get; set; }
    /// <summary>状态</summary>
    public int Status { get; set; }
    /// <summary>入库仓库 Id</summary>
    public long WarehouseId { get; set; }
    /// <summary>供应商 Id</summary>
    public long? SupplierId { get; set; }
    /// <summary>采购订单 Id</summary>
    public long? PurchaseOrderId { get; set; }
    /// <summary>生产工单 Id</summary>
    public long? WorkOrderId { get; set; }
    /// <summary>入库日期</summary>
    public DateTime InboundDate { get; set; }
    /// <summary>过账时间</summary>
    public DateTime? PostedTime { get; set; }
    /// <summary>备注</summary>
    public string Remark { get; set; } = string.Empty;
    /// <summary>入库明细行</summary>
    public List<StockInboundLineDto> Lines { get; set; } = [];
}

/// <summary>
/// 入库明细行
/// </summary>
[Serializable]
public class StockInboundLineDto
{
    /// <summary>明细行主键</summary>
    public long Id { get; set; }
    /// <summary>行号</summary>
    public int LineNo { get; set; }
    /// <summary>行类型</summary>
    public int LineType { get; set; }
    /// <summary>物料 Id</summary>
    public long? MaterialId { get; set; }
    /// <summary>产品 Id</summary>
    public long? ProductId { get; set; }
    /// <summary>入库数量</summary>
    public decimal Qty { get; set; }
    /// <summary>计量单位 Id</summary>
    public long UomId { get; set; }
    /// <summary>来源采购订单明细行 Id</summary>
    public long? SourcePurchaseOrderLineId { get; set; }
    /// <summary>行备注</summary>
    public string Remark { get; set; } = string.Empty;
    /// <summary>序列号（序列号管理物料）</summary>
    public List<string> SerialNos { get; set; } = [];
}

/// <summary>
/// 生产入库过账（按产品 SN）
/// </summary>
public class ProductionInboundPostDto
{
    /// <summary>产品序列号列表</summary>
    public List<string> ProductSerialNos { get; set; } = [];
}
