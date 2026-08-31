namespace NXAI.Product.Domain.Queries;

/// <summary>
/// BOM 明细分页搜索条件。
/// </summary>
public sealed class BomLineSearchCriteria : PagedQueryCriteria
{
    /// <summary>关键字（可解析为 BOM Id，可选）。</summary>
    public string? Keywords { get; init; }
}
