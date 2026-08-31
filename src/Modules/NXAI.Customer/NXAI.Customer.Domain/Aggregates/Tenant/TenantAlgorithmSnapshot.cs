namespace NXAI.Customer.Domain.Aggregates.Tenant;

/// <summary>
/// 租户算法快照（tn_algorithm_snapshot）。
/// </summary>
public class TenantAlgorithmSnapshot
{
    public long Id { get; set; }
    public long CustomerId { get; set; }
    public int Modality { get; set; }
    public long ConfigId { get; set; }
    public long ProviderId { get; set; }
    public string ProviderCode { get; set; } = string.Empty;
    public string ProviderName { get; set; } = string.Empty;
    public string Endpoint { get; set; } = string.Empty;
    public string ConfigJson { get; set; } = "{}";
    public string SnapshotJson { get; set; } = "{}";
    public long ProvisionVersion { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? EffectiveFrom { get; set; }
    public DateTime? EffectiveTo { get; set; }
    public DateTime CreateTime { get; set; }
    public DateTime ModifyTime { get; set; }
}
