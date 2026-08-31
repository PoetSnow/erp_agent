namespace NXAI.Customer.Domain.Aggregates.Tenant;

/// <summary>
/// 调理规则发布 Outbox（tn_regulation_publish_outbox，租户 → Brain）。
/// </summary>
public class TenantRegulationPublishOutbox
{
    public long Id { get; set; }
    public long CustomerId { get; set; }
    public long TemplateId { get; set; }
    public string SnapshotId { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public int ScopeType { get; set; }
    public string PayloadJson { get; set; } = "{}";
    public string Checksum { get; set; } = string.Empty;
    public string BrainBaseUrl { get; set; } = string.Empty;
    public int PushStatus { get; set; }
    public int RetryCount { get; set; }
    public DateTime? NextRetryTime { get; set; }
    public string LastErrorMessage { get; set; } = string.Empty;
    public DateTime? PublishedAt { get; set; }
    public DateTime? PushedAt { get; set; }
    public DateTime CreateTime { get; set; }
    public DateTime ModifyTime { get; set; }
}

/// <summary>Outbox 推送状态。</summary>
public static class TenantRegulationPublishStatus
{
    public const int Pending = 0;
    public const int Success = 1;
    public const int Failed = 2;
    public const int Retrying = 3;
}
