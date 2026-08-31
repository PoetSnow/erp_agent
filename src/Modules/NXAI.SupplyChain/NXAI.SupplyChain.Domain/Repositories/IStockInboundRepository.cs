using NXAI.SupplyChain.Domain.Aggregates;
using NXAI.SupplyChain.Domain.Entities;

namespace NXAI.SupplyChain.Domain.Repositories;

/// <summary>
/// 入库单聚合仓储。负责 <see cref="StockInbound"/> 及其草稿序列号子表的加载与持久化。
/// </summary>
public interface IStockInboundRepository
{
    /// <summary>按主键加载入库单（含明细行），用于写库上下文。</summary>
    Task<StockInbound?> GetForWriteWithLinesAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>按主键加载入库单（含明细行），只读查询。</summary>
    Task<StockInbound?> GetWithLinesAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>插入新入库单聚合。</summary>
    Task InsertAsync(StockInbound inbound, CancellationToken cancellationToken = default);

    /// <summary>批量插入入库草稿序列号（创建采购/生产入库时）。</summary>
    Task InsertSerialsAsync(IReadOnlyList<StockInboundSerial> serials, CancellationToken cancellationToken = default);

    /// <summary>更新已变更的入库单聚合。</summary>
    Task UpdateAsync(StockInbound inbound, CancellationToken cancellationToken = default);

    /// <summary>查询指定入库单下的草稿序列号列表。</summary>
    Task<IReadOnlyList<StockInboundSerial>> GetSerialsByInboundIdAsync(long stockInboundId, CancellationToken cancellationToken = default);
}
