using NXAI.Manufacturing.Domain.Models;
using NXAI.Manufacturing.Domain.Ports;
using NXAI.MasterData.Application.Contracts.Interfaces;

namespace NXAI.Manufacturing.Infrastructure.Readers;

/// <summary>物料主数据 Reader，委托 MasterData 模块服务。</summary>
internal sealed class MaterialReader(IMaterialService materialService) : IMaterialReader
{
    /// <inheritdoc />
    public async Task<MaterialRef?> GetAsync(long materialId, CancellationToken cancellationToken = default)
    {
        var material = await materialService.GetAsync(materialId);
        return material is null ? null : Map(materialId, material.Code, material.Name, material.IsSerialManaged);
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
                result[materialId] = Map(materialId, material.Code, material.Name, material.IsSerialManaged);
            }
        }

        return result;
    }

    /// <summary>MasterData 物料 DTO → 领域引用快照。</summary>
    private static MaterialRef Map(long id, string code, string name, bool isSerialManaged) => new()
    {
        MaterialId = id,
        Code = code,
        Name = name,
        IsSerialManaged = isSerialManaged,
    };
}
