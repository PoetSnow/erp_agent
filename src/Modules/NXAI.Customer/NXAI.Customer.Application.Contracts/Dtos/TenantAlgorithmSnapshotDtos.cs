namespace NXAI.Customer.Application.Contracts.Dtos;

/// <summary>
/// 租户算法快照读模型（tn_algorithm_snapshot → Devices 诊测组 algorithmSnapshot）。
/// </summary>
public sealed class TenantAlgorithmSnapshotDto
{
    public long ConfigId { get; set; }
    public long ProviderId { get; set; }
    public string ProviderCode { get; set; } = string.Empty;
    public int Modality { get; set; }
    public string Endpoint { get; set; } = string.Empty;
    public string ConfigJson { get; set; } = "{}";
}
