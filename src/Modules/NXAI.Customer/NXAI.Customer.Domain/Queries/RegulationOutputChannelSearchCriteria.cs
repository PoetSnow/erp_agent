namespace NXAI.Customer.Domain.Queries;

/// <summary>
/// 调理推荐输出维度分页搜索条件。
/// </summary>
public sealed class RegulationOutputChannelSearchCriteria : PagedQueryCriteria
{
    /// <summary>关键字（编码、名称前缀匹配，可选）。</summary>
    public string? Keywords { get; init; }

    /// <summary>指定客户 Id（可选）。</summary>
    public long? CustomerId { get; init; }

    /// <summary>为 true 时仅查平台默认。</summary>
    public bool PlatformDefaultOnly { get; init; }
}
