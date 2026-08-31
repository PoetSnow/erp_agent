using NXAI.Sales.Domain.Aggregates;

namespace NXAI.Sales.Domain.Queries;

/// <summary>
/// 销售单查询 Port：分页搜索与列表展示，不含写库语义。
/// </summary>
public interface ISalesOrderQuery
{
    /// <summary>按条件分页搜索销售单。</summary>
    Task<PagedResult<SalesOrder>> SearchAsync(
        SalesOrderSearchCriteria criteria,
        CancellationToken cancellationToken = default);
}
