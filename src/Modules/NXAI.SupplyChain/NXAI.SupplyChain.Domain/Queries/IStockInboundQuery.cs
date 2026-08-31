using NXAI.SupplyChain.Domain.Aggregates;

namespace NXAI.SupplyChain.Domain.Queries;

/// <summary>
/// 入库单查询 Port：分页搜索与列表展示，不含写库语义。
/// </summary>
public interface IStockInboundQuery
{
    /// <summary>按条件分页搜索入库单。</summary>
    Task<PagedResult<StockInbound>> SearchAsync(
        StockInboundSearchCriteria criteria,
        CancellationToken cancellationToken = default);
}
