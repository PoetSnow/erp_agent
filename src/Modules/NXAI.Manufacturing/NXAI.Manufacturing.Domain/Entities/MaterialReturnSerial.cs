using NXAI.Infra.Repository;

namespace NXAI.Manufacturing.Domain.Entities;

/// <summary>
/// 生产退料序列号子表（表 <c>mfg_material_return_serial</c>，关联 <c>sc_inventory_serial</c>）。
/// </summary>
public class MaterialReturnSerial : EfBasicAuditEntity
{
    /// <summary>序列号最大长度。</summary>
    public static readonly int SerialNo_MaxLength = 64;

    /// <summary>所属退料单 Id。</summary>
    public long MaterialReturnId { get; set; }

    /// <summary>所属退料行 Id。</summary>
    public long MaterialReturnLineId { get; set; }

    /// <summary>物料 Id。</summary>
    public long MaterialId { get; set; }

    /// <summary>序列号明文。</summary>
    public string SerialNo { get; set; } = string.Empty;

    /// <summary>库存序列号档案 Id（→ sc_inventory_serial，创建时可空）。</summary>
    public long? InventorySerialId { get; set; }
}
