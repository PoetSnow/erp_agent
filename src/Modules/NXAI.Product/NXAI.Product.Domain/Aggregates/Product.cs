using NXAI.Infra.Repository;

namespace NXAI.Product.Domain.Aggregates;

/// <summary>
/// 产品主档（自制 / 外购成品，可售可库存）。
/// </summary>
public class Product : EfFullAuditEntity, ISoftDelete
{
    /// <summary>编码最大长度。</summary>
    public static readonly int Code_MaxLength = 32;
    /// <summary>名称最大长度。</summary>
    public static readonly int Name_MaxLength = 128;
    /// <summary>备注最大长度。</summary>
    public static readonly int Remark_MaxLength = 512;

    /// <summary>编码。</summary>
    public string Code { get; set; } = string.Empty;
    /// <summary>名称。</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 供应来源（见 Application.Contracts.Enums.ProductSupplySource）
    /// </summary>
    public int SupplySource { get; set; }

    /// <summary>Base Uom Id。</summary>
    public long BaseUomId { get; set; }
    /// <summary>Default Supplier Id。</summary>
    public long? DefaultSupplierId { get; set; }
    /// <summary>是否Purchasable。</summary>
    public bool IsPurchasable { get; set; }
    /// <summary>是否Producible。</summary>
    public bool IsProducible { get; set; }
    /// <summary>是否Stockable。</summary>
    public bool IsStockable { get; set; } = true;
    /// <summary>是否序列号管理（销售出库须录 SN）</summary>
    public bool IsSerialManaged { get; set; }
    /// <summary>是否Saleable。</summary>
    public bool IsSaleable { get; set; } = true;
    /// <summary>状态。</summary>
    public bool Status { get; set; } = true;
    /// <summary>备注。</summary>
    public string Remark { get; set; } = string.Empty;
    /// <summary>软删除。</summary>
    public bool IsDeleted { get; set; }
}
