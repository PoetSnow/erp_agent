using NXAI.SupplyChain.Domain.ValueObjects;

namespace NXAI.SupplyChain.Domain.Ports;

/// <summary>
/// 入库单号分配 Port：Infrastructure 实现，含 DB 计数。
/// </summary>
public interface IStockInboundNumberAllocator
{
    /// <summary>分配完整入库单号。</summary>
    Task<StockInboundNumber> AllocateAsync(DateTime inboundDate, CancellationToken cancellationToken = default);
}
