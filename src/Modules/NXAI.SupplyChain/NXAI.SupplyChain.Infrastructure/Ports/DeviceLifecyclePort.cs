using NXAI.Devices.Application.Contracts.Dtos;
using NXAI.Devices.Application.Contracts.Interfaces;
using NXAI.SupplyChain.Domain.Models;
using NXAI.SupplyChain.Domain.Ports;

namespace NXAI.SupplyChain.Infrastructure.Ports;

internal sealed class DeviceLifecyclePort(IDeviceLifecycleService deviceLifecycleService) : IDeviceLifecyclePort
{
    /// <inheritdoc />
    public Task EnableUsageFromSalesOutboundAsync(
        SalesOutboundDeviceSyncCommand command,
        CancellationToken cancellationToken = default) =>
        deviceLifecycleService.EnableUsageFromSalesOutboundAsync(new SalesOutboundDeviceSyncDto
        {
            StockOutboundId = command.StockOutboundId,
            ServiceRegionId = command.ServiceRegionId,
            CustomerId = command.CustomerId,
            ProductSerialNos = command.ProductSerialNos.ToList(),
        }, cancellationToken);
}
