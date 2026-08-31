namespace NXAI.Customer.Application.Contracts.Dtos;

/// <summary>
/// 推送到 AI 大脑的调理方案快照（与 Config Store 概念 schema 对齐）。
/// </summary>
public sealed class RegulationSnapshotPayloadDto
{
    /// <summary>2=多维度策略+规则（唯一支持版本）。</summary>
    public int SchemaVersion { get; set; } = 2;

    public string SnapshotId { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public string TenantId { get; set; } = string.Empty;
    public string TenantCode { get; set; } = string.Empty;
    public int ScopeType { get; set; }
    public long? LegacyCustomerId { get; set; }
    public long? OwnerUserId { get; set; }
    public long? DeviceModelMaterialId { get; set; }

    /// <summary>v1 模板（schemaVersion=1）。</summary>
    public RegulationSnapshotTemplateDto Template { get; set; } = new();
    public List<RegulationSnapshotItemDto> Items { get; set; } = [];

    /// <summary>v2 策略（schemaVersion=2）。</summary>
    public RegulationSnapshotStrategyDto? Strategy { get; set; }
    public List<RegulationSnapshotRuleDto> Rules { get; set; } = [];
    public List<RegulationSnapshotDimensionDto> Dimensions { get; set; } = [];

    /// <summary>
    /// 发布时解析的生效 LLM 提示词（客户营业域绑定优先，否则平台默认）。
    /// Brain 调用 LLM 时使用；与 Strategy.LlmConfig（模型/维度）互补。
    /// </summary>
    public RegulationSnapshotLlmPromptDto? LlmPrompt { get; set; }

    public DateTime PublishedAt { get; set; }
    public string Checksum { get; set; } = string.Empty;
}

/// <summary>打入调理快照的 LLM 提示词（只读副本）。</summary>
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
