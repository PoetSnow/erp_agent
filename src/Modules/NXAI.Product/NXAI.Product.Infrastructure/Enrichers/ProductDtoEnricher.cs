using NXAI.MasterData.Application.Contracts.Interfaces;
using NXAI.Product.Application.Contracts.Dtos;

using NXAI.Product.Application.Contracts.Interfaces;

namespace NXAI.Product.Infrastructure.Enrichers;

/// <summary>
/// 为产品 DTO 填充关联主数据名称。
/// </summary>
public sealed class ProductDtoEnricher(IUnitService unitService) : IProductDtoEnricher
{
    /// <inheritdoc />
    public async Task EnrichAsync(IReadOnlyList<ProductDto> dtos, CancellationToken cancellationToken = default)
    {
        if (dtos.Count == 0)
        {
            return;
        }

        var uomIds = dtos
            .Where(x => x.BaseUomId > 0)
            .Select(x => x.BaseUomId)
            .Distinct()
            .ToList();

        var uomMap = new Dictionary<long, (string Name, string Symbol)>();
        foreach (var uomId in uomIds)
        {
            var unit = await unitService.GetAsync(uomId);
            if (unit is not null)
            {
                uomMap[uomId] = (unit.Name, unit.Symbol);
            }
        }

        foreach (var dto in dtos)
        {
            if (uomMap.TryGetValue(dto.BaseUomId, out var uom))
            {
                dto.BaseUomName = uom.Name;
                dto.BaseUomSymbol = uom.Symbol;
            }
        }
    }
}
