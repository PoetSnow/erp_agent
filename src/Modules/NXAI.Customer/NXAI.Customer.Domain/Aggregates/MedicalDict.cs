using NXAI.Infra.Repository;

namespace NXAI.Customer.Domain.Aggregates;

/// <summary>
/// 医疗业务字典
/// </summary>
public class MedicalDict : EfFullAuditEntity, ISoftDelete
{
    /// <summary>编码最大长度。</summary>
    public static readonly int Code_MaxLength = 32;
    /// <summary>名称最大长度。</summary>
    public static readonly int Name_MaxLength = 64;
    /// <summary>备注最大长度。</summary>
    public static readonly int Remark_MaxLength = 256;
    /// <summary>Modality最大长度。</summary>
    public static readonly int Modality_MaxLength = 16;

    /// <summary>
    /// 字典编码
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 字典名称
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>适用诊测模态（tongue/face/pulse，必填）</summary>
    public string Modality { get; set; } = string.Empty;

    /// <summary>值基数：1=单值 2=多值</summary>
    public int Cardinality { get; set; } = 1;

    /// <summary>
    /// 备注
    /// </summary>
    public string Remark { get; set; } = string.Empty;

    /// <summary>
    /// 启用状态
    /// </summary>
    public bool Status { get; set; } = true;

    /// <summary>
    /// 软删除
    /// </summary>
    public bool IsDeleted { get; set; }
}

/// <summary>
/// 医疗业务字典项
/// </summary>
public class MedicalDictItem : EfFullAuditEntity, ISoftDelete
{
    /// <summary>Label最大长度。</summary>
    public static readonly int Label_MaxLength = 64;
    /// <summary>Value最大长度。</summary>
    public static readonly int Value_MaxLength = 64;
    /// <summary>Tag类型最大长度。</summary>
    public static readonly int TagType_MaxLength = 32;

    /// <summary>
    /// 字典编码
    /// </summary>
    public string DictCode { get; set; } = string.Empty;

    /// <summary>
    /// 显示标签
    /// </summary>
    public string Label { get; set; } = string.Empty;

    /// <summary>
    /// 值
    /// </summary>
    public string Value { get; set; } = string.Empty;

    /// <summary>
    /// 标签样式
    /// </summary>
    public string TagType { get; set; } = string.Empty;

    /// <summary>
    /// 排序号
    /// </summary>
    public int Ordinal { get; set; }

    /// <summary>
    /// 启用状态
    /// </summary>
    public bool Status { get; set; } = true;

    /// <summary>
    /// 软删除
    /// </summary>
    public bool IsDeleted { get; set; }
}
