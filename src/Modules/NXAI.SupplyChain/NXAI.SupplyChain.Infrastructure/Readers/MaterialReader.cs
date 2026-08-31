using NXAI.MasterData.Application.Contracts.Interfaces;
using NXAI.SupplyChain.Domain.Models;
using NXAI.SupplyChain.Domain.Ports;

namespace NXAI.SupplyChain.Infrastructure.Readers;

internal sealed class MaterialReader(IMaterialService materialService) : IMaterialReader
{
    /// <inheritdoc />
    public async Task<MaterialRef?> GetAsync(long materialId, CancellationToken cancellationToken = default)
    {
        var material = await materialService.GetAsync(materialId);
        return material is null ? null : Map(materialId, material.Code, material.Name, material.IsPurchasable, material.Status, material.IsSerialManaged);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyDictionary<long, MaterialRef>> GetManyAsync(
        IReadOnlyCollection<long> materialIds,
        CancellationToken cancellationToken = default)
    {
        var result = new Dictionary<long, MaterialRef>();
        foreach (var materialId in materialIds.Distinct())
        {
            var material = await materialService.GetAsync(materialId);
            if (material is not null)
            {
                result[materialId] = Map(materialId, material.Code, material.Name, material.IsPurchasable, material.Status, material.IsSerialManaged);
            }
        }

        return result;
    }

    private static MaterialRef Map(long id, string code, string name, bool isPurchasable, bool status, bool isSerialManaged) => new()
    {
        MaterialId = id,
        Code = code,
        Name = name,
        IsPurchasable = isPurchasable,
        Status = status,
        IsSerialManaged = isSerialManaged,
    };
}
