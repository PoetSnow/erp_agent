using ProductEntity = NXAI.Product.Domain.Aggregates.Product;

namespace NXAI.Product.Domain.Queries;

/// <summary>
/// 产品查询 Port：分页搜索与列表展示，不含写库语义。
/// </summary>
public interface IProductQuery
{
    /// <summary>按条件分页搜索产品。</summary>
    Task<PagedResult<ProductEntity>> SearchAsync(
        ProductSearchCriteria criteria,
        CancellationToken cancellationToken = default);
}
