namespace NXAI.SupplyChain.Domain.Queries;

/// <summary>
/// 采购单分页搜索条件。
/// </summary>
public sealed class PurchaseOrderSearchCriteria : PagedQueryCriteria
{
    /// <summary>单据状态（可选）。</summary>
    public int? Status { get; init; }

    /// <summary>供应商 Id（可选）。</summary>
    public long? SupplierId { get; init; }

    /// <summary>关键字（单号、备注等，可选）。</summary>
    public string? Keywords { get; init; }
}
