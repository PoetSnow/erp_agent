using NXAI.SupplyChain.Domain.Ports;

namespace NXAI.SupplyChain.Application.Coordination;

/// <summary>
/// 入库单过账/创建所需的 Application 侧数据加载（Domain 零 I/O）。
/// </summary>
public sealed class StockInboundContextLoader(IStockInboundContextReader contextReader)
{
    public Task<IReadOnlyDictionary<long, decimal>> GetPendingInboundQtyByPoLineAsync(
        long purchaseOrderId,
        long? excludeInboundId = null,
        CancellationToken cancellationToken = default) =>
        contextReader.GetPendingInboundQtyByPoLineAsync(purchaseOrderId, excludeInboundId, cancellationToken);
}
