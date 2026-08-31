namespace NXAI.Product.Domain.Queries;

/// <summary>
/// BOM 分页搜索条件。
/// </summary>
public sealed class BomSearchCriteria : PagedQueryCriteria
{
    /// <summary>BOM 类型（可选，用于按业务类型筛选）。</summary>
    public int? BomType { get; init; }

    /// <summary>关键字（编码、名称前缀匹配，可选）。</summary>
    public string? Keywords { get; init; }
}
