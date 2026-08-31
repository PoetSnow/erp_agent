using NXAI.Infra.Repository;

namespace NXAI.SupplyChain.Domain.Entities;

/// <summary>
/// 序列号库存档案
/// </summary>
public class InventorySerial : EfFullAuditEntity
{
    /// <summary>序列号最大长度。</summary>
    public static readonly int SerialNo_MaxLength = 64;
    /// <summary>备注最大长度。</summary>
    public static readonly int Remark_MaxLength = 256;

    /// <summary>物料 Id。</summary>
    public long? MaterialId { get; set; }
    /// <summary>产品 Id。</summary>
    public long? ProductId { get; set; }
    /// <summary>序列号。</summary>
    public string SerialNo { get; set; } = string.Empty;
    /// <summary>仓库 Id。</summary>
    public long WarehouseId { get; set; }
    /// <summary>状态。</summary>
    public int Status { get; set; }
    /// <summary>成品入库单 Id。</summary>
    public long? StockInboundId { get; set; }
    /// <summary>生产工单 Id。</summary>
    public long? WorkOrderId { get; set; }
    /// <summary>生产 Unit Id。</summary>
    public long? ProductUnitId { get; set; }
    /// <summary>Last Transaction Id。</summary>
    public long? LastTransactionId { get; set; }
    /// <summary>备注。</summary>
    public string Remark { get; set; } = string.Empty;
}
