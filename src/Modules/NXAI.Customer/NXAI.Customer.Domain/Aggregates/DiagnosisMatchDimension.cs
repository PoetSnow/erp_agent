using NXAI.Infra.Repository;

namespace NXAI.Customer.Domain.Aggregates;

/// <summary>
/// 诊断匹配维度（平台基础资料，可动态维护；如体质、器官、脉象、舌象、面象）
/// </summary>
public class DiagnosisMatchDimension : EfFullAuditEntity, ISoftDelete
{
    /// <summary>编码最大长度。</summary>
    public static readonly int Code_MaxLength = 32;
    /// <summary>名称最大长度。</summary>
    public static readonly int Name_MaxLength = 64;
    /// <summary>Dict Code最大长度。</summary>
    public static readonly int DictCode_MaxLength = 32;
    /// <summary>Report Field Key最大长度。</summary>
    public static readonly int ReportFieldKey_MaxLength = 64;
    /// <summary>备注最大长度。</summary>
    public static readonly int Remark_MaxLength = 256;

    /// <summary>
    /// 维度编码（如 constitution、organ、pulse）
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 维度名称（如「体质」「器官」「脉象」）
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 关联医疗业务字典编码（对应 <see cref="MedicalDict.Code"/>）
    /// </summary>
    public string DictCode { get; set; } = string.Empty;

    /// <summary>
    /// AI 诊断报告中的字段键（用于取值匹配，如 constitution、pulsePattern）
    /// </summary>
    public string ReportFieldKey { get; set; } = string.Empty;

    /// <summary>所属模态：tongue / face / pulse / derived</summary>
    public string Modality { get; set; } = string.Empty;

    /// <summary>值基数：1=single 2=multiple</summary>
    public int Cardinality { get; set; } = 1;

    /// <summary>值来源：1=vendor 2=llm 3=computed</summary>
    public int ValueSource { get; set; } = 1;

    /// <summary>派生维度父 Id（可空）</summary>
    public long? ParentDimensionId { get; set; }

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
