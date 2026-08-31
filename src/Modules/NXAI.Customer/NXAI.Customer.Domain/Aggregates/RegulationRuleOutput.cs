using NXAI.Infra.Repository;

namespace NXAI.Customer.Domain.Aggregates;

/// <summary>调理规则输出 v2（reg_rule_output）。</summary>
public class RegulationRuleOutput : EfFullAuditEntity, ISoftDelete
{
    public static readonly int Title_MaxLength = 128;
    public static readonly int Content_MaxLength = 65535;
    public static readonly int PresetJson_MaxLength = 65535;

    public long RuleId { get; set; }
    public int ItemType { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string PresetJson { get; set; } = string.Empty;
    public long? RelatedMaterialId { get; set; }
    public int SortNo { get; set; }
    public bool Status { get; set; } = true;
    public bool IsDeleted { get; set; }
}
