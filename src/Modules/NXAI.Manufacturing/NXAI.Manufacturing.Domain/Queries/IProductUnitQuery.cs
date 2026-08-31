using NXAI.Manufacturing.Domain.Aggregates;

namespace NXAI.Manufacturing.Domain.Queries;

/// <summary>
/// 生产 Unit 查询 Port：分页搜索与列表展示，不含写库语义。
/// </summary>
public interface IProductUnitQuery
{
    /// <summary>按条件分页搜索生产 Unit。</summary>
    Task<PagedResult<ProductUnit>> SearchAsync(
        ProductUnitSearchCriteria criteria,
        CancellationToken cancellationToken = default);
}
