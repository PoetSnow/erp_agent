namespace NXAI.SupplyChain.Domain.Queries;

/// <summary>
/// 库存序列号分页搜索条件。
/// </summary>
public sealed class InventorySerialSearchCriteria : PagedQueryCriteria
{
    /// <summary>仓库 Id（可选）。</summary>
    public long? WarehouseId { get; init; }

    /// <summary>物料 Id（可选）。</summary>
    public long? MaterialId { get; init; }

    /// <summary>产品 Id（可选）。</summary>
    public long? ProductId { get; init; }

    /// <summary>序列号状态（可选）。</summary>
    public int? Status { get; init; }

    /// <summary>关键字（序列号等，可选）。</summary>
    public string? Keywords { get; init; }
}
