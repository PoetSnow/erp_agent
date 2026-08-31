using NXAI.Product.Domain.Aggregates;

namespace NXAI.Product.Domain.Queries;

/// <summary>
/// BOM 明细查询 Port：分页搜索与列表展示，不含写库语义。
/// </summary>
public interface IBomLineQuery
{
    /// <summary>按条件分页搜索 BOM 明细。</summary>
    Task<PagedResult<BomLine>> SearchAsync(
        BomLineSearchCriteria criteria,
        CancellationToken cancellationToken = default);
}
