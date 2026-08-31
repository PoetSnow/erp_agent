namespace NXAI.SupplyChain.Domain.Ports;

/// <summary>
/// 入库上下文读 Port：查询采购单关联的在途/待入库数量等辅助信息。
/// </summary>
public interface IStockInboundContextReader
{
    /// <summary>
    /// 按采购单明细行汇总待入库数量（可排除指定入库单，用于编辑场景）。
    /// </summary>
    Task<IReadOnlyDictionary<long, decimal>> GetPendingInboundQtyByPoLineAsync(
        long purchaseOrderId,
        long? excludeInboundId = null,
        CancellationToken cancellationToken = default);
}
