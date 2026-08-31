namespace NXAI.Customer.Domain.Queries;

/// <summary>
/// 医学字典项分页搜索条件。
/// </summary>
public sealed class MedicalDictItemSearchCriteria : PagedQueryCriteria
{
    /// <summary>关键字（字典编码、标签、取值前缀匹配，可选）。</summary>
    public string? Keywords { get; init; }

    /// <summary>字典编码（精确匹配）。</summary>
    public string? DictCode { get; init; }
}
