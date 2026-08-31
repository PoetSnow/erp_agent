namespace NXAI.Brain.Application.Contracts;

/// <summary>LLM 调理推荐结果（evaluate 响应可选字段；真实 LLM 接入后填充）。</summary>
public sealed class LlmRegulationRecommendResult
{
    /// <summary>推荐摘要文案。</summary>
    public string Summary { get; set; } = string.Empty;

    /// <summary>推荐产品列表。</summary>
    public List<LlmRegulationProductItem> Products { get; set; } = [];

    /// <summary>理疗建议。</summary>
    public string Therapy { get; set; } = string.Empty;

    /// <summary>食疗建议。</summary>
    public string Diet { get; set; } = string.Empty;

    /// <summary>命中规则提示（调试用）。</summary>
    public List<string> MatchedRuleHints { get; set; } = [];

    /// <summary>模型原始输出（可选）。</summary>
    public string? RawModelOutput { get; set; }
}

/// <summary>LLM 推荐产品项。</summary>
public sealed class LlmRegulationProductItem
{
    /// <summary>物料 Id（可选）。</summary>
    public long? MaterialId { get; set; }

    /// <summary>展示标题。</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>推荐理由。</summary>
    public string Reason { get; set; } = string.Empty;
}
