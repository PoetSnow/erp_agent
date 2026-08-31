using NXAI.Infra.Repository;

namespace NXAI.Customer.Domain.Aggregates;

/// <summary>调理策略 v2（reg_strategy）。</summary>
public class RegulationStrategy : EfFullAuditEntity, ISoftDelete
{
    public static readonly int Code_MaxLength = 32;
    public static readonly int Name_MaxLength = 128;
    public static readonly int Version_MaxLength = 32;
    public static readonly int Remark_MaxLength = 512;

    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int ScopeType { get; set; }
    public long? CustomerId { get; set; }
    public long? DeviceModelMaterialId { get; set; }
    public int PipelineType { get; set; }
    public string CapabilityConfigJson { get; set; } = "{}";
    public string LlmConfigJson { get; set; } = "{}";
    public bool IsActive { get; set; }
    public bool IsDefault { get; set; }
    public string Version { get; set; } = string.Empty;
    public DateTime? EffectiveFrom { get; set; }
    public DateTime? EffectiveTo { get; set; }
    public bool Status { get; set; } = true;
    public string Remark { get; set; } = string.Empty;
    public bool IsDeleted { get; set; }
}
