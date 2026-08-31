namespace NXAI.SupplyChain.Application.Contracts.Dtos.PurchaseReturn;

/// <summary>
/// 创建采购退货单
/// </summary>
public class PurchaseReturnCreationDto
{
    /// <summary>采购订单 Id</summary>
    public long PurchaseOrderId { get; set; }
    /// <summary>退货仓库 Id</summary>
    public long WarehouseId { get; set; }
    /// <summary>退货日期</summary>
    public DateTime? ReturnDate { get; set; }
    /// <summary>备注</summary>
    public string Remark { get; set; } = string.Empty;
    /// <summary>退货明细行</summary>
    public List<PurchaseReturnLineCreationDto> Lines { get; set; } = [];
}

/// <summary>
/// 采购退货明细行
/// </summary>
public class PurchaseReturnLineCreationDto
{
    /// <summary>采购订单明细行 Id</summary>
    public long PurchaseOrderLineId { get; set; }
    /// <summary>退货数量</summary>
    public decimal Qty { get; set; }
    /// <summary>序列号列表（序列号管理物料/产品必填）</summary>
    public List<string> SerialNos { get; set; } = [];
    /// <summary>行备注</summary>
    public string Remark { get; set; } = string.Empty;
}

/// <summary>
/// 采购退货单详情
/// </summary>
[Serializable]
public class PurchaseReturnDto
{
    /// <summary>主键</summary>
    public long Id { get; set; }
    /// <summary>退货单号</summary>
    public string ReturnNo { get; set; } = string.Empty;
    /// <summary>采购订单 Id</summary>
    public long PurchaseOrderId { get; set; }
    /// <summary>供应商 Id</summary>
    public long SupplierId { get; set; }
    /// <summary>退货仓库 Id</summary>
    public long WarehouseId { get; set; }
    /// <summary>状态</summary>
    public int Status { get; set; }
    /// <summary>退货日期</summary>
    public DateTime ReturnDate { get; set; }
    /// <summary>过账时间</summary>
    public DateTime? PostedTime { get; set; }
    /// <summary>备注</summary>
    public string Remark { get; set; } = string.Empty;
    /// <summary>退货明细行</summary>
    public List<PurchaseReturnLineDto> Lines { get; set; } = [];
}

/// <summary>
/// 采购退货明细行
/// </summary>
[Serializable]
public class PurchaseReturnLineDto
{
    /// <summary>明细行主键</summary>
    public long Id { get; set; }
    /// <summary>行号</summary>
    public int LineNo { get; set; }
    /// <summary>采购订单明细行 Id</summary>
    public long PurchaseOrderLineId { get; set; }
    /// <summary>物料 Id</summary>
    public long? MaterialId { get; set; }
    /// <summary>产品 Id</summary>
    public long? ProductId { get; set; }
    /// <summary>退货数量</summary>
    public decimal Qty { get; set; }
    /// <summary>计量单位 Id</summary>
    public long UomId { get; set; }
    /// <summary>行备注</summary>
    public string Remark { get; set; } = string.Empty;
}

/// <summary>
/// 采购退货单查询
/// </summary>
public class PurchaseReturnSearchDto : SearchPagedDto
{
    /// <summary>状态筛选</summary>
    public int? Status { get; set; }
    /// <summary>采购订单 Id 筛选</summary>
    public long? PurchaseOrderId { get; set; }
}
