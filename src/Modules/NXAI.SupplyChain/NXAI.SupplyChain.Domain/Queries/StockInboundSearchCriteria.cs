namespace NXAI.SupplyChain.Domain.Queries;

/// <summary>
/// 入库单分页搜索条件。
/// </summary>
public sealed class StockInboundSearchCriteria : PagedQueryCriteria
{
    /// <summary>单据状态（可选）。</summary>
    public int? Status { get; init; }

    /// <summary>关联采购单 Id（可选）。</summary>
    public long? PurchaseOrderId { get; init; }

    /// <summary>入库仓库 Id（可选）。</summary>
    public long? WarehouseId { get; init; }

    /// <summary>入库类型（可选）：1 采购入库 · 2 生产入库。</summary>
    public int? InboundType { get; init; }

    /// <summary>关联生产工单 Id（可选）。</summary>
    public long? WorkOrderId { get; init; }

    /// <summary>关键字（单号、备注等，可选）。</summary>
    public string? Keywords { get; init; }
}
