namespace NXAI.Manufacturing.Domain.Queries;

/// <summary>
/// 生产 Unit 分页搜索条件。
/// </summary>
public sealed class ProductUnitSearchCriteria : PagedQueryCriteria
{
    /// <summary>关键字（产品 SN 前缀，可选）。</summary>
    public string? Keywords { get; init; }
}
