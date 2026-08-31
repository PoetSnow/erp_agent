using NXAI.Infra.Repository;

namespace NXAI.SupplyChain.Domain.Entities;

/// <summary>
/// 出库单明细行
/// </summary>
public class StockOutboundLine : EfFullAuditEntity, ISoftDelete
{
    /// <summary>备注最大长度。</summary>
    public static readonly int Remark_MaxLength = 256;

    /// <summary>Sales Kit Bom Code最大长度。</summary>
    public static readonly int SalesKitBomCode_MaxLength = 32;
    /// <summary>Sales Kit Bom Name最大长度。</summary>
    public static readonly int SalesKitBomName_MaxLength = 128;
    /// <summary>Product Code最大长度。</summary>
    public static readonly int ProductCode_MaxLength = 32;
    /// <summary>Product Name最大长度。</summary>
    public static readonly int ProductName_MaxLength = 128;
    /// <summary>Uom Symbol最大长度。</summary>
    public static readonly int UomSymbol_MaxLength = 16;

    /// <summary>Stock Outbound Id。</summary>
    public long StockOutboundId { get; set; }
    /// <summary>行号。</summary>
    public int LineNo { get; set; }
    /// <summary>Sales Order Line Id。</summary>
    public long? SalesOrderLineId { get; set; }
    /// <summary>Sales Order Kit Id。</summary>
    public long? SalesOrderKitId { get; set; }
    /// <summary>Sales Kit Bom Code。</summary>
    public string SalesKitBomCode { get; set; } = string.Empty;
    /// <summary>Sales Kit Bom Name。</summary>
    public string SalesKitBomName { get; set; } = string.Empty;
    /// <summary>Kit数量。</summary>
    public decimal KitQty { get; set; }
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
    /// <summary>是否Serial Managed。</summary>
    public bool IsSerialManaged { get; set; }
    /// <summary>备注。</summary>
    public string Remark { get; set; } = string.Empty;
    /// <summary>软删除。</summary>
    public bool IsDeleted { get; set; }
}
