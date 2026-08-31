using NXAI.SupplyChain.Domain.Models;

namespace NXAI.SupplyChain.Domain.Ports;

/// <summary>
/// 销售履约读 Port：加载出库履约所需的销售订单快照（写见 <see cref="ISalesFulfillmentPort" />）。
/// </summary>
public interface ISalesFulfillmentReader
{
    /// <summary>按销售订单 Id 加载履约上下文快照。</summary>
    Task<FulfillmentSalesOrderSnapshot?> GetForFulfillmentAsync(
        long salesOrderId,
        CancellationToken cancellationToken = default);
}
