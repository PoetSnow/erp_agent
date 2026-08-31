namespace NXAI.SupplyChain.Domain.Queries;

/// <summary>
/// 库存余额分页搜索条件。
/// </summary>
public sealed class InventoryBalanceSearchCriteria : PagedQueryCriteria
{
    /// <summary>仓库 Id（可选）。</summary>
    public long? WarehouseId { get; init; }

    /// <summary>物料 Id（可选）。</summary>
    public long? MaterialId { get; init; }

    /// <summary>产品 Id（可选）。</summary>
    public long? ProductId { get; init; }
}
