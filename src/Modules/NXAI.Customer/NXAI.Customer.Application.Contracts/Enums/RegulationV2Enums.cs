namespace NXAI.Customer.Application.Contracts.Enums;

/// <summary>调理策略 pipeline 类型。</summary>
public enum RegulationPipelineType
{
    DirectMatch = 1,
    PulsePatternMatch = 2,
    PulseOrganMatch = 3,
    LlmConstitutionFromPulse = 4,
    Composite = 5,
}

/// <summary>模态组合模式（capabilityConfig）。</summary>
public enum ModalityCombinationMode
{
    Single = 1,
    Any = 2,
    All = 3,
}

/// <summary>规则条件组合模式。</summary>
public enum RegulationMatchRuleMode
{
    Any = 1,
    All = 2,
    First = 3,
}

/// <summary>维度所属模态。</summary>
public enum DiagnosisDimensionModality
{
    Tongue = 1,
    Face = 2,
    Pulse = 3,
    Derived = 4,
}

/// <summary>维度值基数。</summary>
public enum DiagnosisDimensionCardinality
{
    Single = 1,
    Multiple = 2,
}

/// <summary>维度值来源。</summary>
public enum DiagnosisDimensionValueSource
{
    Vendor = 1,
    Llm = 2,
    Computed = 3,
}

/// <summary>规则条件运算符。</summary>
public enum RegulationConditionOperator
{
    Eq = 1,
    In = 2,
    Contains = 3,
}

/// <summary>脉诊 handScope。</summary>
public enum PulseHandScope
{
    Any = 1,
    Left = 2,
    Right = 3,
    Both = 4,
}
