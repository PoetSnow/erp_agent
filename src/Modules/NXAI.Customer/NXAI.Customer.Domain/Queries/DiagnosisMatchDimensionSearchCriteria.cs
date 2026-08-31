namespace NXAI.Customer.Domain.Queries;

/// <summary>
/// 诊断匹配维度分页搜索条件。
/// </summary>
public sealed class DiagnosisMatchDimensionSearchCriteria : PagedQueryCriteria
{
    /// <summary>关键字（编码、名称前缀匹配，可选）。</summary>
    public string? Keywords { get; init; }
}
