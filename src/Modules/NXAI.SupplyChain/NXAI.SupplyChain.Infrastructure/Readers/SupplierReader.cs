using NXAI.MasterData.Application.Contracts.Interfaces;
using NXAI.SupplyChain.Domain.Models;
using NXAI.SupplyChain.Domain.Ports;

namespace NXAI.SupplyChain.Infrastructure.Readers;

internal sealed class SupplierReader(ISupplierService supplierService) : ISupplierReader
{
    /// <inheritdoc />
    public async Task<SupplierRef?> GetAsync(long supplierId, CancellationToken cancellationToken = default)
    {
        var supplier = await supplierService.GetAsync(supplierId);
        return supplier is null
            ? null
            : new SupplierRef
            {
                Id = supplier.Id,
                Code = supplier.Code ?? string.Empty,
                Name = supplier.Name ?? string.Empty
            };
    }

    /// <inheritdoc />
    public async Task<IReadOnlyDictionary<long, SupplierRef>> GetManyAsync(
        IEnumerable<long> supplierIds,
        CancellationToken cancellationToken = default)
    {
        var map = new Dictionary<long, SupplierRef>();
        foreach (var id in supplierIds.Where(x => x > 0).Distinct())
        {
            var item = await GetAsync(id, cancellationToken);
            if (item is not null)
            {
                map[id] = item;
            }
        }

        return map;
    }
}
