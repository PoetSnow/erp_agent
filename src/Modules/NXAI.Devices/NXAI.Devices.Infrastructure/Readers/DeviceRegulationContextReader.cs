using NXAI.Devices.Application.Contracts.Dtos;
using NXAI.Devices.Application.Contracts.Interfaces;
using NXAI.Devices.Domain.Repositories;

namespace NXAI.Devices.Infrastructure.Readers;

internal sealed class DeviceRegulationContextReader(IDeviceRepository repo) : IDeviceRegulationContextReader
{
    public async Task<DeviceRegulationContextDto?> GetAsync(long deviceId, CancellationToken cancellationToken = default)
    {
        var device = await repo.GetAsync(deviceId, cancellationToken);
        if (device is null)
        {
            return null;
        }

        var customerId = device.CustomerId ?? device.LegacyCustomerId;
        return new DeviceRegulationContextDto
        {
            DeviceId = device.Id,
            CustomerId = customerId,
            LegacyCustomerId = device.LegacyCustomerId,
            DeviceModelMaterialId = null,
        };
    }
}
