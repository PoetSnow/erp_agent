namespace NXAI.SupplyChain.Domain.Queries;

/// <summary>
/// 库存查询 Port：余额与序列号档案的分页搜索，不含写库语义。
/// </summary>
public interface IInventoryQuery
{
    /// <summary>按条件分页搜索库存余额。</summary>
    Task<PagedResult<Domain.Entities.InventoryBalance>> SearchBalancesAsync(
        InventoryBalanceSearchCriteria criteria,
        CancellationToken cancellationToken = default);

    /// <summary>按条件分页搜索库存序列号档案。</summary>
    Task<PagedResult<Domain.Entities.InventorySerial>> SearchSerialsAsync(
        InventorySerialSearchCriteria criteria,
        CancellationToken cancellationToken = default);
}
