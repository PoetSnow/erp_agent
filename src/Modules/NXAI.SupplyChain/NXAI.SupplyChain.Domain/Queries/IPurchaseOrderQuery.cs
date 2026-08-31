using NXAI.SupplyChain.Domain.Aggregates;

namespace NXAI.SupplyChain.Domain.Queries;

/// <summary>
/// 采购单查询 Port：分页搜索与列表展示，不含写库语义。
/// </summary>
public interface IPurchaseOrderQuery
{
    /// <summary>按条件分页搜索采购单。</summary>
    Task<PagedResult<PurchaseOrder>> SearchAsync(
        PurchaseOrderSearchCriteria criteria,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 按物料或产品查询近期历史采购价（含已确认/部分收货/完成；排除作废）。
    /// </summary>
    Task<IReadOnlyList<PurchasePriceHistoryRow>> ListPriceHistoryAsync(
        long? materialId,
        long? productId,
        int take,
        CancellationToken cancellationToken = default);
}
