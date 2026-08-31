using NXAI.SupplyChain.Domain.Aggregates;
using NXAI.SupplyChain.Domain.Entities;

namespace NXAI.SupplyChain.Domain.Repositories;

/// <summary>
/// 出库单聚合仓储。负责 <see cref="StockOutbound"/> 及其序列号子表的加载与持久化。
/// </summary>
public interface IStockOutboundRepository
{
    /// <summary>按主键加载出库单（含明细行），只读查询。</summary>
    Task<StockOutbound?> GetWithLinesAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>按主键加载出库单（含明细行），用于写库上下文。</summary>
    Task<StockOutbound?> GetForWriteWithLinesAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>按主键加载出库单头（不含明细），用于作废等仅需头的场景。</summary>
    Task<StockOutbound?> GetForWriteAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>插入新出库单聚合。</summary>
    Task InsertAsync(StockOutbound outbound, CancellationToken cancellationToken = default);

    /// <summary>更新已变更的出库单聚合。</summary>
    Task UpdateAsync(StockOutbound outbound, CancellationToken cancellationToken = default);

    /// <summary>查询指定出库单下的产品序列号列表。</summary>
    Task<IReadOnlyList<StockOutboundSerial>> GetSerialsByOutboundIdAsync(long stockOutboundId, CancellationToken cancellationToken = default);

    /// <summary>删除指定出库单下的产品序列号占用记录。</summary>
    Task DeleteSerialsByOutboundIdAsync(long stockOutboundId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 创建销售出库前释放作废单占用的序列号，并校验其余占用冲突。
    /// </summary>
    Task PrepareProductSerialsForSalesOutboundAsync(
        IReadOnlyList<(long ProductId, string SerialNo)> serialKeys,
        CancellationToken cancellationToken = default);
}
