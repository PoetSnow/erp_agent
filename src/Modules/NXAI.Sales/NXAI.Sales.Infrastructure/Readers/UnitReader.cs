using NXAI.MasterData.Application.Contracts.Interfaces;
using NXAI.Sales.Domain.Models;
using NXAI.Sales.Domain.Ports;

namespace NXAI.Sales.Infrastructure.Readers;

internal sealed class UnitReader(IUnitService unitService) : IUnitReader
{
    /// <inheritdoc />
    public async Task<UnitRef?> GetAsync(long unitId, CancellationToken cancellationToken = default)
    {
        var unit = await unitService.GetAsync(unitId);
        return unit is null
            ? null
            : new UnitRef
            {
                Id = unit.Id,
                Symbol = unit.Symbol,
                Name = unit.Name,
            };
    }
}
