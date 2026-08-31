using NXAI.Infra.Repository;

namespace NXAI.Customer.Domain.Aggregates;

/// <summary>
/// 调理推荐输出维度（平台维护：理疗/食疗/产品等，决定矩阵列与客户可填内容类型）
/// </summary>
public class RegulationOutputChannel : EfFullAuditEntity, ISoftDelete
{
    /// <summary>编码最大长度。</summary>
    public static readonly int Code_MaxLength = 32;
    /// <summary>名称最大长度。</summary>
    public static readonly int Name_MaxLength = 64;
    /// <summary>备注最大长度。</summary>
    public static readonly int Remark_MaxLength = 256;

    /// <summary>维度编码（如 physical_therapy）</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>客户可见名称（如 理疗）</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>对应 RegulationTemplateItemType 枚举值</summary>
    public int ItemType { get; set; }

    /// <summary>客户 Id；null 表示平台默认（未单独配置的客户沿用）</summary>
    public long? CustomerId { get; set; }

    /// <summary>排序号</summary>
    public int SortNo { get; set; } = 10;

    /// <summary>启用状态</summary>
    public bool Status { get; set; } = true;

    /// <summary>备注</summary>
    public string Remark { get; set; } = string.Empty;

    /// <summary>软删除</summary>
    public bool IsDeleted { get; set; }
}
