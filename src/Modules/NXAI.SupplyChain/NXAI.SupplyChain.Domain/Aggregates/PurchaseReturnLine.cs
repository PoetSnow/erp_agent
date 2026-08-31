using NXAI.Infra.Repository;

namespace NXAI.SupplyChain.Domain.Aggregates;

/// <summary>
/// 采购退货明细行
/// </summary>
public class PurchaseReturnLine : EfFullAuditEntity, ISoftDelete
{
    /// <summary>备注最大长度。</summary>
    public static readonly int Remark_MaxLength = 256;

    /// <summary>Purchase Return Id。</summary>
    public long PurchaseReturnId { get; set; }
    /// <summary>行号。</summary>
    public int LineNo { get; set; }
    /// <summary>Purchase Order Line Id。</summary>
    public long PurchaseOrderLineId { get; set; }
    /// <summary>物料 Id。</summary>
    public long? MaterialId { get; set; }
    /// <summary>产品 Id。</summary>
    public long? ProductId { get; set; }
    /// <summary>数量。</summary>
    public decimal Qty { get; set; }
    /// <summary>计量单位 Id。</summary>
    public long UomId { get; set; }
    /// <summary>备注。</summary>
    public string Remark { get; set; } = string.Empty;
    /// <summary>软删除。</summary>
    public bool IsDeleted { get; set; }
}
