namespace NXAI.SupplyChain.Domain.Ports;

/// <summary>
/// 销售履约写 Port：回写发货量（读见 <see cref="ISalesFulfillmentReader" />）。
/// </summary>
public interface ISalesFulfillmentPort
{
    /// <summary>记录销售订单明细行的已发货数量。</summary>
    Task RecordShipmentAsync(
        long salesOrderLineId,
        decimal qty,
        CancellationToken cancellationToken = default);
}
