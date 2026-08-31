using NXAI.SupplyChain.Domain.Aggregates;
using NXAI.SupplyChain.Domain.Models;
using NXAI.SupplyChain.Domain.Ports;

namespace NXAI.SupplyChain.Application.Coordination;

/// <summary>
/// 销售出库过账后的跨域副作用：回写销售发货量、同步设备生命周期。
/// </summary>
public sealed class StockOutboundCoordinator(
    ISalesFulfillmentPort salesFulfillmentPort,
    ISalesFulfillmentReader salesFulfillmentReader,
    IDeviceLifecyclePort deviceLifecyclePort)
{
    public async Task RecordShipmentsAsync(
        StockOutbound outbound,
        CancellationToken cancellationToken = default)
    {
        foreach (var line in outbound.Lines.Where(x => !x.IsDeleted && x.SalesOrderLineId.HasValue))
        {
            await salesFulfillmentPort.RecordShipmentAsync(line.SalesOrderLineId!.Value, line.Qty, cancellationToken);
        }
    }

    public async Task SyncDevicesAfterSalesPostAsync(
        StockOutbound outbound,
        long stockOutboundId,
        IReadOnlyList<string> productSerialNos,
        CancellationToken cancellationToken = default)
    {
        if (outbound.OutboundType != StockOutbound.OutboundTypeSales)
        {
            return;
        }

        long? serviceRegionId = null;
        long? customerId = outbound.CustomerId;
        if (outbound.SalesOrderId.HasValue)
        {
            var fulfillment = await salesFulfillmentReader.GetForFulfillmentAsync(outbound.SalesOrderId.Value, cancellationToken);
            serviceRegionId = fulfillment?.ServiceRegionId;
            customerId ??= fulfillment?.CustomerId;
        }

        await deviceLifecyclePort.EnableUsageFromSalesOutboundAsync(new SalesOutboundDeviceSyncCommand
        {
            StockOutboundId = stockOutboundId,
            ServiceRegionId = serviceRegionId,
            CustomerId = customerId,
            ProductSerialNos = productSerialNos,
        }, cancellationToken);
    }
}
