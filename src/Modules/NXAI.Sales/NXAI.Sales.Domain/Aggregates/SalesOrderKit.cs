using NXAI.Infra.Repository;

namespace NXAI.Sales.Domain.Aggregates;

/// <summary>
/// 销售订单套装行（一个订单可含多个销售 BOM，套数可调）
/// </summary>
public class SalesOrderKit : EfFullAuditEntity, ISoftDelete
{
    /// <summary>Sales Kit Bom Code最大长度。</summary>
    public static readonly int SalesKitBomCode_MaxLength = 32;
    /// <summary>Sales Kit Bom Name最大长度。</summary>
    public static readonly int SalesKitBomName_MaxLength = 128;
    /// <summary>Sales Kit Bom Version最大长度。</summary>
    public static readonly int SalesKitBomVersion_MaxLength = 16;

    /// <summary>Sales Order Id。</summary>
    public long SalesOrderId { get; set; }
    /// <summary>Kit Line号。</summary>
    public int KitLineNo { get; set; }
    /// <summary>Sales Kit Bom Id。</summary>
    public long SalesKitBomId { get; set; }
    /// <summary>Kit数量。</summary>
    public decimal KitQty { get; set; }
    /// <summary>Sales Kit Bom Code。</summary>
    public string SalesKitBomCode { get; set; } = string.Empty;
    /// <summary>Sales Kit Bom Name。</summary>
    public string SalesKitBomName { get; set; } = string.Empty;
    /// <summary>Sales Kit Bom Version。</summary>
    public string SalesKitBomVersion { get; set; } = string.Empty;
    /// <summary>软删除。</summary>
    public bool IsDeleted { get; set; }
}
