using NXAI.Infra.Repository;

namespace NXAI.Manufacturing.Domain.Entities;

/// <summary>
/// Unit 返工记录
/// </summary>
public class ProductUnitRework : EfBasicAuditEntity
{
    /// <summary>组件 SN 最大长度。</summary>
    public static readonly int ComponentSn_MaxLength = 64;
    /// <summary>Reason最大长度。</summary>
    public static readonly int Reason_MaxLength = 512;

    /// <summary>生产 Unit Id。</summary>
    public long ProductUnitId { get; set; }
    /// <summary>组件类型。</summary>
    public int ComponentType { get; set; }
    /// <summary>Old Component Sn。</summary>
    public string OldComponentSn { get; set; } = string.Empty;
    /// <summary>New Component Sn。</summary>
    public string NewComponentSn { get; set; } = string.Empty;
    /// <summary>Material Return Id。</summary>
    public long? MaterialReturnId { get; set; }
    /// <summary>Reason。</summary>
    public string Reason { get; set; } = string.Empty;
}
