using NXAI.Infra.Repository;

namespace NXAI.SupplyChain.Domain.Aggregates;

/// <summary>
/// 采购退货序列号
/// </summary>
public class PurchaseReturnSerial : EfBasicAuditEntity
{
    /// <summary>序列号最大长度。</summary>
    public static readonly int SerialNo_MaxLength = 64;

    /// <summary>Purchase Return Id。</summary>
    public long PurchaseReturnId { get; set; }
    /// <summary>Purchase Return Line Id。</summary>
    public long PurchaseReturnLineId { get; set; }
    /// <summary>物料 Id。</summary>
    public long MaterialId { get; set; }
    /// <summary>序列号。</summary>
    public string SerialNo { get; set; } = string.Empty;
}
