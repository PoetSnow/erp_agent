using NXAI.MasterData.Application.Contracts.Interfaces;
using NXAI.Sales.Domain.Models;
using NXAI.Sales.Domain.Ports;

namespace NXAI.Sales.Infrastructure.Readers;

internal sealed class ServiceRegionReader(IServiceRegionService serviceRegionService) : IServiceRegionReader
{
    /// <inheritdoc />
    public async Task<ServiceRegionRef?> GetAsync(long serviceRegionId, CancellationToken cancellationToken = default)
    {
        var region = await serviceRegionService.GetAsync(serviceRegionId);
        return region is null
            ? null
            : new ServiceRegionRef
            {
                Id = region.Id,
                Code = region.Code,
                Status = region.Status,
            };
    }
}
