using NXAI.MasterData.Application.Contracts.Interfaces;
using NXAI.SupplyChain.Domain.Models;
using NXAI.SupplyChain.Domain.Ports;

namespace NXAI.SupplyChain.Infrastructure.Readers;

internal sealed class UnitReader(IUnitService unitService) : IUnitReader
{
    /// <inheritdoc />
    public async Task<UnitRef?> GetAsync(long unitId, CancellationToken cancellationToken = default)
    {
        var unit = await unitService.GetAsync(unitId);
        return unit is null ? null : new UnitRef { Id = unit.Id };
    }
}
