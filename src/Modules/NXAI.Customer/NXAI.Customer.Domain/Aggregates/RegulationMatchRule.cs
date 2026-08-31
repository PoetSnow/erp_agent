using NXAI.Infra.Repository;

namespace NXAI.Customer.Domain.Aggregates;

/// <summary>调理匹配规则 v2（reg_match_rule）。</summary>
public class RegulationMatchRule : EfFullAuditEntity, ISoftDelete
{
    public static readonly int Code_MaxLength = 32;
    public static readonly int Name_MaxLength = 128;
    public static readonly int Remark_MaxLength = 256;

    public long StrategyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int Priority { get; set; } = 100;
    public int MatchMode { get; set; } = 1;
    public string ConditionsJson { get; set; } = "[]";
    public bool Status { get; set; } = true;
    public string Remark { get; set; } = string.Empty;
    public bool IsDeleted { get; set; }
}
