namespace NXAI.SupplyChain.Application.Contracts.Dtos.PurchaseOrder;

/// <summary>
/// 采购单查询
/// </summary>
public class PurchaseOrderSearchDto : SearchPagedDto
{
    /// <summary>状态筛选</summary>
    public int? Status { get; set; }
    /// <summary>供应商 Id 筛选</summary>
    public long? SupplierId { get; set; }
}

/// <summary>
/// 采购单详情
/// </summary>
[Serializable]
public class PurchaseOrderDto
{
    /// <summary>主键</summary>
    public long Id { get; set; }
    /// <summary>采购单号</summary>
    public string OrderNo { get; set; } = string.Empty;
    /// <summary>供应商 Id</summary>
    public long SupplierId { get; set; }
    /// <summary>采购分类</summary>
    public int PurchaseCategory { get; set; }
    /// <summary>下单日期</summary>
    public DateTime OrderDate { get; set; }
    /// <summary>预计到货日期</summary>
    public DateTime? ExpectedDate { get; set; }
    /// <summary>状态</summary>
    public int Status { get; set; }
    /// <summary>总金额</summary>
    public decimal? TotalAmount { get; set; }
    /// <summary>备注</summary>
    public string Remark { get; set; } = string.Empty;
    /// <summary>采购明细行</summary>
    public List<PurchaseOrderLineDto> Lines { get; set; } = [];
}

/// <summary>
/// 采购明细
/// </summary>
[Serializable]
public class PurchaseOrderLineDto
{
    /// <summary>明细行主键</summary>
    public long Id { get; set; }
    /// <summary>行号</summary>
    public int LineNo { get; set; }
    /// <summary>行类型（1=物料，2=产品）</summary>
    public int LineType { get; set; }
    /// <summary>物料 Id</summary>
    public long? MaterialId { get; set; }
    /// <summary>产品 Id</summary>
    public long? ProductId { get; set; }
    /// <summary>采购数量</summary>
    public decimal Qty { get; set; }
    /// <summary>已收货数量</summary>
    public decimal ReceivedQty { get; set; }
    /// <summary>计量单位 Id</summary>
    public long UomId { get; set; }
    /// <summary>单价</summary>
    public decimal? UnitPrice { get; set; }
    /// <summary>行备注</summary>
    public string Remark { get; set; } = string.Empty;
}
