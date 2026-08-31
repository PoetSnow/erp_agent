using NXAI.Infra.Repository;

namespace NXAI.Manufacturing.Domain.Aggregates;

/// <summary>
/// 生产退料明细行（表 <c>mfg_material_return_line</c>）。
/// </summary>
public class MaterialReturnLine : EfFullAuditEntity, ISoftDelete
{
    /// <summary>行备注最大长度。</summary>
    public static readonly int Remark_MaxLength = 256;

    /// <summary>所属退料单 Id。</summary>
    public long MaterialReturnId { get; set; }

    /// <summary>行号（单内唯一）。</summary>
    public int LineNo { get; set; }

    /// <summary>物料 Id。</summary>
    public long MaterialId { get; set; }

    /// <summary>退料数量。</summary>
    public decimal Qty { get; set; }

    /// <summary>行备注。</summary>
    public string Remark { get; set; } = string.Empty;

    /// <summary>软删除标记。</summary>
    public bool IsDeleted { get; set; }
}
