using NXAI.MasterData.Application.Contracts.Interfaces;
using NXAI.Devices.Domain.Models;
using NXAI.Devices.Domain.Ports;

namespace NXAI.Devices.Infrastructure.Readers;

internal sealed class ServiceRegionReader(IServiceRegionService serviceRegionService) : IServiceRegionReader
{
    /// <inheritdoc />
    public async Task<ServiceRegionBootstrap?> GetByIdAsync(long serviceRegionId, CancellationToken cancellationToken = default)
    {
        var region = await serviceRegionService.GetAsync(serviceRegionId);
        return region is null ? null : Map(region);
    }

    /// <inheritdoc />
    public async Task<ServiceRegionBootstrap?> GetDefaultAsync(CancellationToken cancellationToken = default)
    {
        var region = await serviceRegionService.GetDefaultAsync();
        return region is null ? null : Map(region);
    }

    private static ServiceRegionBootstrap Map(MasterData.Application.Contracts.Dtos.ServiceRegionDto region) => new()
    {
        Id = region.Id,
        Code = region.Code,
        Name = region.Name,
        ApiBaseUrl = region.ApiBaseUrl,
        PortalBaseUrl = region.PortalBaseUrl,
        AppUiProfile = string.IsNullOrWhiteSpace(region.AppUiProfile) ? "{}" : region.AppUiProfile,
        Status = region.Status,
    };
}
