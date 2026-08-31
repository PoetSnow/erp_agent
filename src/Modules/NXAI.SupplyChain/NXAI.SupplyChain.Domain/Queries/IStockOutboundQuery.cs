using NXAI.SupplyChain.Domain.Aggregates;

namespace NXAI.SupplyChain.Domain.Queries;

/// <summary>
/// 出库单查询 Port：分页搜索与列表展示，不含写库语义。
/// </summary>
public interface IStockOutboundQuery
{
    /// <summary>按条件分页搜索出库单。</summary>
    Task<PagedResult<StockOutbound>> SearchAsync(
        StockOutboundSearchCriteria criteria,
        CancellationToken cancellationToken = default);

    /// <summary>判断指定销售订单是否存在进行中的出库单。</summary>
    Task<bool> HasActiveOutboundForSalesOrderAsync(
        long salesOrderId,
        CancellationToken cancellationToken = default);
}
