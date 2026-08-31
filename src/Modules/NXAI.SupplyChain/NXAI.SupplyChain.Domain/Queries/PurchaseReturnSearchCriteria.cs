namespace NXAI.SupplyChain.Domain.Queries;

/// <summary>
/// 采购退货单分页搜索条件。
/// </summary>
public sealed class PurchaseReturnSearchCriteria : PagedQueryCriteria
{
    /// <summary>单据状态（可选）。</summary>
    public int? Status { get; init; }

    /// <summary>关联采购单 Id（可选）。</summary>
    public long? PurchaseOrderId { get; init; }
}
