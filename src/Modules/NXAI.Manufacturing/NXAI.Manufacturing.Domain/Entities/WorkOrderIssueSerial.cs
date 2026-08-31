using NXAI.Infra.Repository;

namespace NXAI.Manufacturing.Domain.Entities;

/// <summary>
/// 生产领料序列号
/// </summary>
public class WorkOrderIssueSerial : EfFullAuditEntity
{
    /// <summary>序列号最大长度。</summary>
    public static readonly int SerialNo_MaxLength = 64;

    /// <summary>
    /// 领料单 Id
    /// </summary>
    public long WorkOrderIssueId { get; set; }

    /// <summary>
    /// 领料行 Id（可挂到对应物料行）
    /// </summary>
    public long? WorkOrderIssueLineId { get; set; }

    /// <summary>
    /// 物料 Id
    /// </summary>
    public long MaterialId { get; set; }

    /// <summary>
    /// 序列号
    /// </summary>
    public string SerialNo { get; set; } = string.Empty;

    /// <summary>
    /// 序列号库存档案 Id（→ sc_inventory_serial）
    /// </summary>
    public long? InventorySerialId { get; set; }
}
