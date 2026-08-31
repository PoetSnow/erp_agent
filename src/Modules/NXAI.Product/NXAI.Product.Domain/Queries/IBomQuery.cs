using NXAI.Product.Domain.Aggregates;

namespace NXAI.Product.Domain.Queries;

/// <summary>
/// BOM 查询 Port：分页搜索与列表展示，不含写库语义。
/// </summary>
public interface IBomQuery
{
    /// <summary>按条件分页搜索 BOM。</summary>
    Task<PagedResult<Bom>> SearchAsync(
        BomSearchCriteria criteria,
        CancellationToken cancellationToken = default);
}
