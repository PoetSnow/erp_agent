namespace NXAI.SupplyChain.Application.Contracts.Dtos.PurchaseOrder;

/// <summary>
/// 采购单创建 DTO
/// </summary>
public class PurchaseOrderCreationDto
{
    /// <summary>
    /// 幂等键（客户端生成，重复提交返回同一采购单）
    /// </summary>
    public string IdempotencyKey { get; set; } = string.Empty;

    /// <summary>
    /// 供应商 Id
    /// </summary>
    public long SupplierId { get; set; }

    /// <summary>
    /// 采购分类（可选；未指定时根据明细行推断）
    /// </summary>
    public int? PurchaseCategory { get; set; }

    /// <summary>
    /// 预计到货日期
    /// </summary>
    public DateTime? ExpectedDate { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Remark { get; set; } = string.Empty;

    /// <summary>采购明细行</summary>
    public List<PurchaseOrderLineCreationDto> Lines { get; set; } = [];
}

/// <summary>
/// 物料采购单创建 DTO（客户端物料采购入口）
/// </summary>
public class MaterialPurchaseOrderCreationDto
{
    /// <summary>幂等键</summary>
    public string IdempotencyKey { get; set; } = string.Empty;
    /// <summary>供应商 Id</summary>
    public long SupplierId { get; set; }
    /// <summary>预计到货日期</summary>
    public DateTime? ExpectedDate { get; set; }
    /// <summary>备注</summary>
    public string Remark { get; set; } = string.Empty;
    /// <summary>物料采购明细行</summary>
    public List<MaterialPurchaseOrderLineCreationDto> Lines { get; set; } = [];
}

/// <summary>
/// 成品采购单创建 DTO（客户端成品采购入口）
/// </summary>
public class ProductPurchaseOrderCreationDto
{
    /// <summary>幂等键</summary>
    public string IdempotencyKey { get; set; } = string.Empty;
    /// <summary>供应商 Id</summary>
    public long SupplierId { get; set; }
    /// <summary>预计到货日期</summary>
    public DateTime? ExpectedDate { get; set; }
    /// <summary>备注</summary>
    public string Remark { get; set; } = string.Empty;
    /// <summary>成品采购明细行</summary>
    public List<ProductPurchaseOrderLineCreationDto> Lines { get; set; } = [];
}

/// <summary>
/// 采购明细
/// </summary>
public class PurchaseOrderLineCreationDto
{
    /// <summary>
    /// 行类型：1=物料，2=产品
    /// </summary>
    public int LineType { get; set; } = (int)Enums.PurchaseOrderLineType.Material;

    /// <summary>
    /// 幂等键（同一采购单内唯一，可选）
    /// </summary>
    public string IdempotencyKey { get; set; } = string.Empty;

    /// <summary>
    /// 物料 Id（LineType=Material 时必填）
    /// </summary>
    public long? MaterialId { get; set; }

    /// <summary>
    /// 产品 Id（LineType=Product 时必填）
    /// </summary>
    public long? ProductId { get; set; }

    /// <summary>
    /// 采购数量
    /// </summary>
    public decimal Qty { get; set; }

    /// <summary>
    /// 计量单位 Id
    /// </summary>
    public long UomId { get; set; }

    /// <summary>
    /// 单价
    /// </summary>
    public decimal? UnitPrice { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Remark { get; set; } = string.Empty;
}

/// <summary>
/// 物料采购明细
/// </summary>
public class MaterialPurchaseOrderLineCreationDto
{
    /// <summary>幂等键</summary>
    public string IdempotencyKey { get; set; } = string.Empty;
    /// <summary>物料 Id</summary>
    public long MaterialId { get; set; }
    /// <summary>采购数量</summary>
    public decimal Qty { get; set; }
    /// <summary>计量单位 Id</summary>
    public long UomId { get; set; }
    /// <summary>单价</summary>
    public decimal? UnitPrice { get; set; }
    /// <summary>备注</summary>
    public string Remark { get; set; } = string.Empty;
}

/// <summary>
/// 成品采购明细
/// </summary>
public class ProductPurchaseOrderLineCreationDto
{
    /// <summary>幂等键</summary>
    public string IdempotencyKey { get; set; } = string.Empty;
    /// <summary>产品 Id</summary>
    public long ProductId { get; set; }
    /// <summary>采购数量</summary>
    public decimal Qty { get; set; }
    /// <summary>计量单位 Id</summary>
    public long UomId { get; set; }
    /// <summary>单价</summary>
    public decimal? UnitPrice { get; set; }
    /// <summary>备注</summary>
    public string Remark { get; set; } = string.Empty;
}
