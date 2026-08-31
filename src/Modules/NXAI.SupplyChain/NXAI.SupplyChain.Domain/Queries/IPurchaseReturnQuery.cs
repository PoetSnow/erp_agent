using NXAI.SupplyChain.Domain.Aggregates;

namespace NXAI.SupplyChain.Domain.Queries;

/// <summary>
/// 采购退货单查询 Port：分页搜索与列表展示，不含写库语义。
/// </summary>
public interface IPurchaseReturnQuery
{
    /// <summary>按条件分页搜索采购退货单。</summary>
    Task<PagedResult<PurchaseReturn>> SearchAsync(
        PurchaseReturnSearchCriteria criteria,
        CancellationToken cancellationToken = default);
}
