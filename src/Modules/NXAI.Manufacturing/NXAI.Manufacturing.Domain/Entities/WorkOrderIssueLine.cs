using NXAI.Infra.Repository;

namespace NXAI.Manufacturing.Domain.Entities;

/// <summary>
/// 生产领料单行（数量）
/// </summary>
public class WorkOrderIssueLine : EfFullAuditEntity
{
    /// <summary>
    /// 领料单 Id
    /// </summary>
    public long WorkOrderIssueId { get; set; }

    /// <summary>
    /// 行号
    /// </summary>
    public int LineNo { get; set; }

    /// <summary>
    /// 物料 Id（BOM 子件，→ md_material）
    /// </summary>
    public long MaterialId { get; set; }

    /// <summary>
    /// BOM 明细行 Id（溯源，→ pd_bom_line）
    /// </summary>
    public long? BomLineId { get; set; }

    /// <summary>
    /// 应领数量（可按 BOM×计划量冗余）
    /// </summary>
    public decimal RequiredQty { get; set; }

    /// <summary>
    /// 实领数量
    /// </summary>
    public decimal IssuedQty { get; set; }

    /// <summary>
    /// 单位 Id（→ md_unit）
    /// </summary>
    public long UomId { get; set; }
}
