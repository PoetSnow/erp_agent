using NXAI.Infra.Repository;

namespace NXAI.Sales.Domain.Aggregates;

/// <summary>
/// 销售订单明细行
/// </summary>
public class SalesOrderLine : EfFullAuditEntity, ISoftDelete
{
    /// <summary>备注最大长度。</summary>
    public static readonly int Remark_MaxLength = 256;
    /// <summary>Product Code最大长度。</summary>
    public static readonly int ProductCode_MaxLength = 32;
    /// <summary>Product Name最大长度。</summary>
    public static readonly int ProductName_MaxLength = 128;
    /// <summary>Uom Symbol最大长度。</summary>
    public static readonly int UomSymbol_MaxLength = 16;
    /// <summary>Uom Name最大长度。</summary>
    public static readonly int UomName_MaxLength = 64;

    /// <summary>Sales Order Id。</summary>
    public long SalesOrderId { get; set; }
    /// <summary>Sales Order Kit Id。</summary>
    public long? SalesOrderKitId { get; set; }
    /// <summary>BOM 行 Id。</summary>
    public long? BomLineId { get; set; }
    /// <summary>行号。</summary>
    public int LineNo { get; set; }
    /// <summary>产品 Id。</summary>
    public long ProductId { get; set; }
    /// <summary>Product Code。</summary>
    public string ProductCode { get; set; } = string.Empty;
    /// <summary>Product Name。</summary>
    public string ProductName { get; set; } = string.Empty;
    /// <summary>数量。</summary>
    public decimal Qty { get; set; }
    /// <summary>计量单位 Id。</summary>
    public long UomId { get; set; }
    /// <summary>Uom Symbol。</summary>
    public string UomSymbol { get; set; } = string.Empty;
    /// <summary>Uom Name。</summary>
    public string UomName { get; set; } = string.Empty;
    /// <summary>Unit Price。</summary>
    public decimal UnitPrice { get; set; }
    /// <summary>Line Amount。</summary>
    public decimal LineAmount { get; set; }
    /// <summary>Shipped数量。</summary>
    public decimal ShippedQty { get; set; }
    /// <summary>备注。</summary>
    public string Remark { get; set; } = string.Empty;
    /// <summary>软删除。</summary>
    public bool IsDeleted { get; set; }
}
