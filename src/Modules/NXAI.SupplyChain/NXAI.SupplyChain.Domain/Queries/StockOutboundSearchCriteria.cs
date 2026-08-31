namespace NXAI.SupplyChain.Domain.Queries;

/// <summary>
/// 出库单分页搜索条件。
/// </summary>
public sealed class StockOutboundSearchCriteria : PagedQueryCriteria
{
    /// <summary>单据状态（可选）。</summary>
    public int? Status { get; init; }

    /// <summary>关联销售订单 Id（可选）。</summary>
    public long? SalesOrderId { get; init; }
}
