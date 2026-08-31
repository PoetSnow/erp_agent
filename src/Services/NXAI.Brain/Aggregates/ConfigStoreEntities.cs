namespace NXAI.Brain.Application.Aggregates;

/// <summary>ai_regulation_snapshot</summary>
public class AiRegulationSnapshot
{
    public long Id { get; set; }
    public string SnapshotId { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public string TenantId { get; set; } = string.Empty;
    public string TenantCode { get; set; } = string.Empty;
    public int ScopeType { get; set; }
    public long? LegacyCustomerId { get; set; }
    public long? OwnerUserId { get; set; }
    public long? DeviceModelMaterialId { get; set; }
    public long? TemplateId { get; set; }
    public string TemplateCode { get; set; } = string.Empty;
    public string TemplateName { get; set; } = string.Empty;
    public string PayloadJson { get; set; } = "{}";
    public string Checksum { get; set; } = string.Empty;
    public DateTime PublishedAt { get; set; }
    public string SourceHost { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public string SupersededBy { get; set; } = string.Empty;
    public DateTime CreateTime { get; set; }
}

/// <summary>ai_regulation_active_index</summary>
public class AiRegulationActiveIndex
{
    public long Id { get; set; }
    public string TenantId { get; set; } = string.Empty;
    public int ScopeType { get; set; }
    public long? LegacyCustomerId { get; set; }
    public long? OwnerUserId { get; set; }
    public long? DeviceModelMaterialId { get; set; }
    public string SnapshotId { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public DateTime ActivatedAt { get; set; }
    public DateTime CreateTime { get; set; }
    public DateTime ModifyTime { get; set; }
}

/// <summary>ai_config_push_receipt</summary>
public class AiConfigPushReceipt
{
    public long Id { get; set; }
    public int ReceiptType { get; set; }
    public string SnapshotId { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public string TenantId { get; set; } = string.Empty;
    public long? LegacyCustomerId { get; set; }
    public string SourceHost { get; set; } = string.Empty;
    public string IdempotencyKey { get; set; } = string.Empty;
    public int HttpStatus { get; set; }
    public int Status { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;
    public DateTime ReceivedAt { get; set; }
}

/// <summary>ai_device_registry</summary>
public class AiDeviceRegistry
{
    public long DeviceId { get; set; }
    public string TenantId { get; set; } = string.Empty;
    public string TenantCode { get; set; } = string.Empty;
    public long? LegacyCustomerId { get; set; }
    public long? OwnerUserId { get; set; }
    public long? DeviceModelMaterialId { get; set; }
    public long? ServiceRegionId { get; set; }
    public string TenantApiBaseUrl { get; set; } = string.Empty;
    public string LlmProfileCode { get; set; } = string.Empty;
    public string RegulationSnapshotRef { get; set; } = string.Empty;
    public int Status { get; set; } = 1;
    public DateTime? RegisteredAt { get; set; }
    public DateTime? LastSyncedAt { get; set; }
    public string? PayloadJson { get; set; }
    public DateTime CreateTime { get; set; }
    public DateTime ModifyTime { get; set; }
}

/// <summary>ai_llm_profile（Console 推送镜像）</summary>
public class AiLlmProfile
{
    public long Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ProviderCode { get; set; } = string.Empty;
    public string ModelName { get; set; } = string.Empty;
    public string Endpoint { get; set; } = string.Empty;
    public string? ConfigJson { get; set; }
    public string SecretRef { get; set; } = string.Empty;
    /// <summary>1=启用 2=停用</summary>
    public int Status { get; set; } = 1;
    public bool IsDefault { get; set; }
    public string Remark { get; set; } = string.Empty;
    public long CreateBy { get; set; }
    public DateTime CreateTime { get; set; }
    public long ModifyBy { get; set; }
    public DateTime ModifyTime { get; set; }
}
