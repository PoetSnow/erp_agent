using NXAI.Infra.Repository;

namespace NXAI.Customer.Domain.Aggregates;

/// <summary>
/// 调理方案维度子项（平台基础资料，客户不可随意新增；关联 <see cref="DiagnosisMatchDimension"/>）
/// </summary>
public class DiagnosisMatchDimensionItem : EfFullAuditEntity, ISoftDelete
{
    /// <summary>编码最大长度。</summary>
    public static readonly int Code_MaxLength = 32;
    /// <summary>名称最大长度。</summary>
    public static readonly int Name_MaxLength = 64;
    /// <summary>Match Value最大长度。</summary>
    public static readonly int MatchValue_MaxLength = 64;
    /// <summary>Match Label最大长度。</summary>
    public static readonly int MatchLabel_MaxLength = 64;
    /// <summary>备注最大长度。</summary>
    public static readonly int Remark_MaxLength = 256;

    /// <summary>
    /// 诊断匹配维度 Id
    /// </summary>
    public long MatchDimensionId { get; set; }

    /// <summary>
    /// 子项编码（如 QIXU、SPLEEN、PULSE_THIN）
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 子项名称（如「气虚」「脾」「细脉」）
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 匹配值（对应 <see cref="MedicalDictItem.Value"/>，与 AI 诊断报告取值对齐）
    /// </summary>
    public string MatchValue { get; set; } = string.Empty;

    /// <summary>
    /// 显示名（冗余快照）
    /// </summary>
    public string MatchLabel { get; set; } = string.Empty;

    /// <summary>
    /// 排序号
    /// </summary>
    public int SortNo { get; set; }

    /// <summary>
    /// 启用状态
    /// </summary>
    public bool Status { get; set; } = true;

    /// <summary>
    /// 备注
    /// </summary>
    public string Remark { get; set; } = string.Empty;

    /// <summary>
    /// 软删除
    /// </summary>
    public bool IsDeleted { get; set; }
}
