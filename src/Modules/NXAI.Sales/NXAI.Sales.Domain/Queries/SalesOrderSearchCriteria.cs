namespace NXAI.Sales.Domain.Queries;

/// <summary>
/// 销售单分页搜索条件。
/// </summary>
public sealed class SalesOrderSearchCriteria : PagedQueryCriteria
{
    /// <summary>单据状态（可选）。</summary>
    public int? Status { get; init; }
}
