using NXAI.Customer.Application.Contracts.Enums;

namespace NXAI.Customer.Application.Contracts.Dtos;

public sealed class RegulationCapabilityConfigDto
{
    public List<string> Modalities { get; set; } = [];
    public ModalityCombinationMode CombinationMode { get; set; } = ModalityCombinationMode.Any;
    public List<string> RequiredModalities { get; set; } = [];
    /// <summary>槽位模式：off | standalone | composite_member（舌/面/脉）</summary>
    public Dictionary<string, string>? Slots { get; set; }
    /// <summary>rule_table | llm（llm 后续实现）</summary>
    public string OutputMode { get; set; } = "rule_table";
}

public sealed class RegulationLlmConfigDto
{
    public List<string> InputDimensions { get; set; } = ["pulse_pattern"];
    public string OutputDimensionCode { get; set; } = "constitution_derived";
    public PulseHandScope HandScope { get; set; } = PulseHandScope.Any;
    public string? LlmProfileCode { get; set; }
}

public sealed class RegulationMatchConditionDto
{
    public string DimensionCode { get; set; } = string.Empty;
    public string Modality { get; set; } = string.Empty;
    public RegulationConditionOperator Operator { get; set; } = RegulationConditionOperator.Eq;
    public List<string> Values { get; set; } = [];
    public PulseHandScope HandScope { get; set; } = PulseHandScope.Any;
}

public class RegulationStrategyCreationDto : InputDto
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public RegulationTemplateScopeType ScopeType { get; set; }
    public long? CustomerId { get; set; }
    public long? DeviceModelMaterialId { get; set; }
    public RegulationPipelineType PipelineType { get; set; } = RegulationPipelineType.DirectMatch;
    public RegulationCapabilityConfigDto CapabilityConfig { get; set; } = new();
    public RegulationLlmConfigDto? LlmConfig { get; set; }
    public bool IsActive { get; set; }
    public bool IsDefault { get; set; }
    public string Version { get; set; } = string.Empty;
    public DateTime? EffectiveFrom { get; set; }
    public DateTime? EffectiveTo { get; set; }
    public bool Status { get; set; } = true;
    public string Remark { get; set; } = string.Empty;
}

public class RegulationStrategyUpdationDto : RegulationStrategyCreationDto;

public class RegulationStrategyDto : RegulationStrategyCreationDto
{
    public long Id { get; set; }
}

public class RegulationMatchRuleCreationDto : InputDto
{
    public long StrategyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int Priority { get; set; } = 100;
    public RegulationMatchRuleMode MatchMode { get; set; } = RegulationMatchRuleMode.Any;
    public List<RegulationMatchConditionDto> Conditions { get; set; } = [];
    public bool Status { get; set; } = true;
    public string Remark { get; set; } = string.Empty;
}

public class RegulationMatchRuleUpdationDto : RegulationMatchRuleCreationDto;

public class RegulationMatchRuleDto : RegulationMatchRuleCreationDto
{
    public long Id { get; set; }
}

public class RegulationRuleOutputCreationDto : InputDto
{
    public long RuleId { get; set; }
    public RegulationTemplateItemType ItemType { get; set; }
    public string Title { get; set; } = string.Empty;
    /// <summary>富文本 HTML（图文推荐内容）</summary>
    public string Content { get; set; } = string.Empty;
    public string PresetJson { get; set; } = string.Empty;
    public long? RelatedMaterialId { get; set; }
    /// <summary>绑定的匹配维度编码（与规则条件对应）</summary>
    public string DimensionCode { get; set; } = string.Empty;
    /// <summary>绑定的维度取值（如 黄苔、细脉）</summary>
    public string MatchValue { get; set; } = string.Empty;
    public long? DimensionItemId { get; set; }
    public int SortNo { get; set; }
    public bool Status { get; set; } = true;
}

public class RegulationRuleOutputUpdationDto : RegulationRuleOutputCreationDto;

public class RegulationRuleOutputDto : RegulationRuleOutputCreationDto
{
    public long Id { get; set; }
}

public sealed class RegulationStrategyBundleDto
{
    public RegulationStrategyDto Strategy { get; set; } = new();
    public List<RegulationMatchRuleBundleDto> Rules { get; set; } = [];
}

public sealed class RegulationMatchRuleBundleDto
{
    public RegulationMatchRuleDto Rule { get; set; } = new();
    public List<RegulationRuleOutputDto> Outputs { get; set; } = [];
}

public sealed class RegulationStrategyBundleSaveDto
{
    public RegulationStrategyUpdationDto Strategy { get; set; } = new();
    public List<RegulationMatchRuleBundleSaveDto> Rules { get; set; } = [];
}

public sealed class RegulationMatchRuleBundleSaveDto
{
    public long? Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int Priority { get; set; } = 100;
    public RegulationMatchRuleMode MatchMode { get; set; } = RegulationMatchRuleMode.Any;
    public List<RegulationMatchConditionDto> Conditions { get; set; } = [];
    public bool Status { get; set; } = true;
    public string Remark { get; set; } = string.Empty;
    public List<RegulationRuleOutputBundleSaveDto> Outputs { get; set; } = [];
}

public sealed class RegulationRuleOutputBundleSaveDto
{
    public long? Id { get; set; }
    public RegulationTemplateItemType ItemType { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string PresetJson { get; set; } = string.Empty;
    public long? RelatedMaterialId { get; set; }
    public string DimensionCode { get; set; } = string.Empty;
    public string MatchValue { get; set; } = string.Empty;
    public long? DimensionItemId { get; set; }
    public int SortNo { get; set; }
    public bool Status { get; set; } = true;
}
