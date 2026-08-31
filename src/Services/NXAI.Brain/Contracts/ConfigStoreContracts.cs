namespace NXAI.Brain.Application.Contracts;

public sealed class RegulationSnapshotPayloadDto
{
    public int SchemaVersion { get; set; } = 1;
    public string SnapshotId { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public string TenantId { get; set; } = string.Empty;
    public string TenantCode { get; set; } = string.Empty;
    public int ScopeType { get; set; }
    public long? LegacyCustomerId { get; set; }
    public long? OwnerUserId { get; set; }
    public long? DeviceModelMaterialId { get; set; }
    public RegulationSnapshotTemplateDto Template { get; set; } = new();
    public List<RegulationSnapshotItemDto> Items { get; set; } = [];
    public RegulationSnapshotStrategyDto? Strategy { get; set; }
    public List<RegulationSnapshotRuleDto> Rules { get; set; } = [];
    public List<RegulationSnapshotDimensionDto> Dimensions { get; set; } = [];
    /// <summary>发布时打入的客户/平台生效提示词；Brain 调用 LLM 使用。</summary>
    public RegulationSnapshotLlmPromptDto? LlmPrompt { get; set; }
    public DateTime PublishedAt { get; set; }
    public string Checksum { get; set; } = string.Empty;
}

public sealed class RegulationSnapshotLlmPromptDto
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string BusinessDomain { get; set; } = string.Empty;
    public string SystemPrompt { get; set; } = string.Empty;
    public string UserPromptTemplate { get; set; } = string.Empty;
    /// <summary>customer | platform</summary>
    public string Source { get; set; } = string.Empty;
}

public sealed class RegulationSnapshotTemplateDto
{
    public long Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int ScopeType { get; set; }
    public long? CustomerId { get; set; }
    public long? DeviceModelMaterialId { get; set; }
    public long MatchDimensionId { get; set; }
    public string Version { get; set; } = string.Empty;
}

public sealed class RegulationSnapshotItemDto
{
    public long Id { get; set; }
    public int ItemType { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string PresetJson { get; set; } = string.Empty;
    public long DimensionItemId { get; set; }
    public int SortNo { get; set; }
}

public sealed class RegulationCapabilityConfigDto
{
    public List<string> Modalities { get; set; } = [];
    public int CombinationMode { get; set; } = 2;
    public List<string> RequiredModalities { get; set; } = [];
}

public sealed class RegulationLlmConfigDto
{
    public List<string> InputDimensions { get; set; } = [];
    public string OutputDimensionCode { get; set; } = "constitution_derived";
    public int HandScope { get; set; } = 1;
    public string? LlmProfileCode { get; set; }
}

public sealed class RegulationSnapshotStrategyDto
{
    public long Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int ScopeType { get; set; }
    public long? CustomerId { get; set; }
    public long? DeviceModelMaterialId { get; set; }
    public int PipelineType { get; set; }
    public RegulationCapabilityConfigDto CapabilityConfig { get; set; } = new();
    public RegulationLlmConfigDto? LlmConfig { get; set; }
    public string Version { get; set; } = string.Empty;
}

public sealed class RegulationMatchConditionDto
{
    public string DimensionCode { get; set; } = string.Empty;
    public string Modality { get; set; } = string.Empty;
    public int Operator { get; set; } = 1;
    public List<string> Values { get; set; } = [];
    public int HandScope { get; set; } = 1;
}

public sealed class RegulationSnapshotRuleDto
{
    public long Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int Priority { get; set; }
    public int MatchMode { get; set; }
    public List<RegulationMatchConditionDto> Conditions { get; set; } = [];
    public List<RegulationSnapshotRuleOutputDto> Outputs { get; set; } = [];
}

public sealed class RegulationSnapshotRuleOutputDto
{
    public long Id { get; set; }
    public int ItemType { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string PresetJson { get; set; } = string.Empty;
    public long? RelatedMaterialId { get; set; }
    public string DimensionCode { get; set; } = string.Empty;
    public string MatchValue { get; set; } = string.Empty;
    public long? DimensionItemId { get; set; }
    public int SortNo { get; set; }
}

public sealed class RegulationSnapshotDimensionDto
{
    public long Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Modality { get; set; } = string.Empty;
    public int Cardinality { get; set; }
    public int ValueSource { get; set; }
    public string ReportFieldKey { get; set; } = string.Empty;
    public string DictCode { get; set; } = string.Empty;
}

public sealed class DiagnosisFactBagDto
{
    public long? DeviceId { get; set; }
    public List<string> CompletedModalities { get; set; } = [];

    /// <summary>厂商诊测结论文案（原样），key 如 constitution / summary</summary>
    public Dictionary<string, string> ConclusionTexts { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    public Dictionary<string, object?> Fields { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    public List<PulsePatternFactDto> PulsePatterns { get; set; } = [];
}

public sealed class PulsePatternFactDto
{
    public string Hand { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? Label { get; set; }
}

public sealed class RegulationEvaluateRequestDto
{
    public long DeviceId { get; set; }
    public DiagnosisFactBagDto Facts { get; set; } = new();
}

public sealed class RegulationEvaluateResponseDto
{
    public long DeviceId { get; set; }
    public string? SnapshotId { get; set; }
    public int SchemaVersion { get; set; }
    public long? MatchedRuleId { get; set; }
    public string? MatchedRuleCode { get; set; }
    public List<RegulationSnapshotRuleOutputDto> Outputs { get; set; } = [];
    public Dictionary<string, string> DerivedFields { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>P3：LLM 推荐结果（outputMode=llm 时有值）</summary>
    public LlmRegulationRecommendResult? LlmRecommendation { get; set; }

    public string? Message { get; set; }
}

public sealed class ConfigReceiveResponseDto
{
    public string Status { get; set; } = string.Empty;
    public string? SnapshotId { get; set; }
    public string? Version { get; set; }
    public string? Message { get; set; }
}

public sealed class DeviceRegistryUpsertDto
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
    public string? PayloadJson { get; set; }
}

/// <summary>Console 推送 / 更新 LLM 模型目录到 Brain</summary>
public sealed class LlmProfileUpsertDto
{
    public long Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ProviderCode { get; set; } = string.Empty;
    public string ModelName { get; set; } = string.Empty;
    public string Endpoint { get; set; } = string.Empty;
    public string ConfigJson { get; set; } = "{}";
    public string SecretRef { get; set; } = string.Empty;
    /// <summary>true=启用</summary>
    public bool Enabled { get; set; } = true;
    public bool IsDefault { get; set; }
    public string Remark { get; set; } = string.Empty;
}

public sealed class RegulationResolveResponseDto
{
    public long DeviceId { get; set; }
    public string? SnapshotId { get; set; }
    public string? Version { get; set; }
    public int ScopeType { get; set; }
    public string? TenantId { get; set; }
    public RegulationSnapshotPayloadDto? Snapshot { get; set; }
}
