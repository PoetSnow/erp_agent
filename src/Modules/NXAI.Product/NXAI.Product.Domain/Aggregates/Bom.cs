using NXAI.Infra.Repository;

namespace NXAI.Product.Domain.Aggregates;

/// <summary>
/// BOM 头。生产配方：物料 → 一个成品；销售套装：多个成品组合销售。
/// </summary>
public class Bom : EfFullAuditEntity, ISoftDelete
{
    /// <summary>编码最大长度。</summary>
    public static readonly int Code_MaxLength = 32;
    /// <summary>名称最大长度。</summary>
    public static readonly int Name_MaxLength = 128;
    /// <summary>乐观锁版本号最大长度。</summary>
    public static readonly int Version_MaxLength = 16;
    /// <summary>备注最大长度。</summary>
    public static readonly int Remark_MaxLength = 512;

    /// <summary>编码。</summary>
    public string Code { get; set; } = string.Empty;
    /// <summary>名称。</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>乐观锁版本号。</summary>
    public string Version { get; set; } = string.Empty;

    /// <summary>
    /// BOM 类型（见 Application.Contracts.Enums.BomType）
    /// </summary>
    public int BomType { get; set; }

    /// <summary>
    /// 生产 BOM：要生产的目标成品（如四诊仪）。销售套装可为空。
    /// </summary>
    public long? OutputProductId { get; set; }

    /// <summary>是否Default。</summary>
    public bool IsDefault { get; set; }
    /// <summary>Effective From。</summary>
    public DateTime? EffectiveFrom { get; set; }
    /// <summary>Effective To。</summary>
    public DateTime? EffectiveTo { get; set; }
    /// <summary>状态。</summary>
    public bool Status { get; set; } = true;
    /// <summary>备注。</summary>
    public string Remark { get; set; } = string.Empty;
    /// <summary>软删除。</summary>
    public bool IsDeleted { get; set; }
}
