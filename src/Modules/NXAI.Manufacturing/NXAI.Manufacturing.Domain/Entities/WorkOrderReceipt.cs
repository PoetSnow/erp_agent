using NXAI.Infra.Repository;

namespace NXAI.Manufacturing.Domain.Entities;

/// <summary>
/// 生产完工入库单
/// </summary>
public class WorkOrderReceipt : EfFullAuditEntity, ISoftDelete
{
    /// <summary>入库单号最大长度。</summary>
    public static readonly int ReceiptNo_MaxLength = 32;
    /// <summary>备注最大长度。</summary>
    public static readonly int Remark_MaxLength = 512;

    /// <summary>
    /// 完工单号
    /// </summary>
    public string ReceiptNo { get; set; } = string.Empty;

    /// <summary>
    /// 生产工单 Id
    /// </summary>
    public long WorkOrderId { get; set; }

    /// <summary>
    /// 成品入库仓库（→ md_warehouse）
    /// </summary>
    public long WarehouseId { get; set; }

    /// <summary>
    /// 本次完工数量
    /// </summary>
    public decimal ReceiptQty { get; set; }

    /// <summary>
    /// 完工日期
    /// </summary>
    public DateTime ReceiptDate { get; set; }

    /// <summary>
    /// 过账后关联供应链入库单 Id（→ sc_stock_inbound）
    /// </summary>
    public long? StockInboundId { get; set; }

    /// <summary>
    /// 状态（见 Application.Contracts.Enums.WorkOrderReceiptStatus）
    /// </summary>
    public int Status { get; set; }

    /// <summary>
    /// 过账时间
    /// </summary>
    public DateTime? PostedTime { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Remark { get; set; } = string.Empty;

    /// <summary>
    /// 软删除
    /// </summary>
    public bool IsDeleted { get; set; }
}
