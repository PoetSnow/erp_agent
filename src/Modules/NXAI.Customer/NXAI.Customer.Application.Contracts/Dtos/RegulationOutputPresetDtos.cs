namespace NXAI.Customer.Application.Contracts.Dtos;

/// <summary>产品池条目（矩阵「产品」列）</summary>
public sealed class RegulationProductPoolItemDto
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public long? RelatedMaterialId { get; set; }
    public int Weight { get; set; } = 1;
}

/// <summary>产品池抽样策略</summary>
public sealed class RegulationPickPolicyDto
{
    /// <summary>random | weighted | rotate</summary>
    public string Mode { get; set; } = "random";
    public int PickCount { get; set; } = 1;
}

/// <summary>规则输出 presetJson 结构（维度绑定 + 可选产品池）</summary>
public sealed class RegulationOutputPresetDto
{
    public string DimensionCode { get; set; } = string.Empty;
    public string MatchValue { get; set; } = string.Empty;
    public long? DimensionItemId { get; set; }
    public List<RegulationProductPoolItemDto> ProductPool { get; set; } = [];
    public RegulationPickPolicyDto PickPolicy { get; set; } = new();
}
