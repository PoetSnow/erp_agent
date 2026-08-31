using NXAI.Manufacturing.Domain.Models;
using NXAI.Manufacturing.Domain.Ports;
using NXAI.MasterData.Application.Contracts.Interfaces;

namespace NXAI.Manufacturing.Infrastructure.Readers;

/// <summary>仓库主数据 Reader，委托 MasterData 模块服务。</summary>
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
                Name = warehouse.Name,
                Status = warehouse.Status,
            };
    }
}
