namespace NXAI.Product.Domain.Queries;

/// <summary>
/// 产品分页搜索条件。
/// </summary>
public sealed class ProductSearchCriteria : PagedQueryCriteria
{
    /// <summary>关键字（编码、名称前缀匹配，可选）。</summary>
    public string? Keywords { get; init; }
}
