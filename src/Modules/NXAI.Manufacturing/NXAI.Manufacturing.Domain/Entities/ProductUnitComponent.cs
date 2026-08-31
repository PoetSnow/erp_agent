using NXAI.Infra.Repository;

namespace NXAI.Manufacturing.Domain.Entities;

/// <summary>
/// Unit 关键件组件
/// </summary>
public class ProductUnitComponent : EfFullAuditEntity
{
    /// <summary>组件 SN 最大长度。</summary>
    public static readonly int ComponentSn_MaxLength = 64;

    /// <summary>生产 Unit Id。</summary>
    public long ProductUnitId { get; set; }
    /// <summary>BOM 行 Id。</summary>
    public long? BomLineId { get; set; }
    /// <summary>组件类型。</summary>
    public int ComponentType { get; set; }
    /// <summary>物料 Id。</summary>
    public long MaterialId { get; set; }
    /// <summary>组件 SN。</summary>
    public string ComponentSn { get; set; } = string.Empty;
    /// <summary>库存序列号档案 Id。</summary>
    public long? InventorySerialId { get; set; }
    /// <summary>是否生效。</summary>
    public bool IsActive { get; set; } = true;
}
