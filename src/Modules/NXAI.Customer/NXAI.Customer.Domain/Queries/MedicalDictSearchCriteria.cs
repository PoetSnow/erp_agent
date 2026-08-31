namespace NXAI.Customer.Domain.Queries;

/// <summary>
/// 医学字典分页搜索条件。
/// </summary>
public sealed class MedicalDictSearchCriteria : PagedQueryCriteria
{
    /// <summary>关键字（编码、名称前缀匹配，可选）。</summary>
    public string? Keywords { get; init; }

    /// <summary>诊测类型（可选）。</summary>
    public string? Modality { get; init; }

    /// <summary>启用状态（可选）。</summary>
    public bool? Status { get; init; }
}
