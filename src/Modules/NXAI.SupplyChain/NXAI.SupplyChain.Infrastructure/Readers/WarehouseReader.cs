using NXAI.MasterData.Application.Contracts.Interfaces;
using NXAI.SupplyChain.Domain.Models;
using NXAI.SupplyChain.Domain.Ports;

namespace NXAI.SupplyChain.Infrastructure.Readers;

internal sealed class WarehouseReader(IWarehouseService warehouseService) : IWarehouseReader
{
    /// <inheritdoc />
    public async Task<WarehouseRef?> GetAsync(long warehouseId, CancellationToken cancellationToken = default)
    {
        var warehouse = await warehouseService.GetAsync(warehouseId);
        return warehouse is null
            ? null
            : new WarehouseRef
            {
                Id = warehouse.Id,
                Code = warehouse.Code,
                Status = warehouse.Status,
            };
    }
}
