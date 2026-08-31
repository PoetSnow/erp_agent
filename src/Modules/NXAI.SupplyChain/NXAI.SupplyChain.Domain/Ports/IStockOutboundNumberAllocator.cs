using NXAI.SupplyChain.Domain.ValueObjects;

namespace NXAI.SupplyChain.Domain.Ports;

/// <summary>
/// 出库单号分配 Port：Infrastructure 实现，含 DB 计数。
/// </summary>
public interface IStockOutboundNumberAllocator
{
    /// <summary>分配完整出库单号。</summary>
    Task<StockOutboundNumber> AllocateAsync(DateTime outboundDate, CancellationToken cancellationToken = default);
}
