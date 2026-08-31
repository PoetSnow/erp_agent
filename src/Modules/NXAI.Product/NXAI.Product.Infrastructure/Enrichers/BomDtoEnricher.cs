using NXAI.MasterData.Application.Contracts.Interfaces;
using NXAI.Product.Application.Contracts.Dtos;
using NXAI.Product.Domain.Repositories;

using NXAI.Product.Application.Contracts.Interfaces;

namespace NXAI.Product.Infrastructure.Enrichers;

/// <summary>
/// 为 BOM / 明细 DTO 填充关联主数据名称（跨模块 Id 引用）。
/// </summary>
public sealed class BomDtoEnricher(
    IProductRepository productRepository,
    IMaterialService materialService,
    IUnitService unitService) :     IBomDtoEnricher
{
    /// <inheritdoc />
    public async Task EnrichBomsAsync(IReadOnlyList<BomDto> dtos, CancellationToken cancellationToken = default)
    {
        if (dtos.Count == 0)
        {
            return;
        }

        var productIds = dtos
            .Where(x => x.OutputProductId is > 0)
            .Select(x => x.OutputProductId!.Value)
            .Distinct()
            .ToList();

        if (productIds.Count == 0)
        {
            return;
        }

        var products = await productRepository.GetByIdsAsync(productIds, cancellationToken);
        var productMap = products.ToDictionary(x => x.Id);
        foreach (var dto in dtos)
        {
            if (dto.OutputProductId is > 0 && productMap.TryGetValue(dto.OutputProductId.Value, out var product))
            {
                dto.OutputProductCode = product.Code;
                dto.OutputProductName = product.Name;
            }
        }
    }

    /// <inheritdoc />
    public async Task EnrichLinesAsync(IReadOnlyList<BomLineDto> dtos, CancellationToken cancellationToken = default)
    {
        if (dtos.Count == 0)
        {
            return;
        }

        var productIds = dtos
            .Where(x => x.ProductId is > 0)
            .Select(x => x.ProductId!.Value)
            .Distinct()
            .ToList();

        if (productIds.Count > 0)
        {
            var products = await productRepository.GetByIdsAsync(productIds, cancellationToken);
            var productMap = products.ToDictionary(x => x.Id);
            foreach (var dto in dtos)
            {
                if (dto.ProductId is > 0 && productMap.TryGetValue(dto.ProductId.Value, out var product))
                {
                    dto.ProductCode = product.Code;
                    dto.ProductName = product.Name;
                }
            }
        }

        var materialIds = dtos
            .Where(x => x.MaterialId is > 0)
            .Select(x => x.MaterialId!.Value)
            .Distinct()
            .ToList();

        foreach (var materialId in materialIds)
        {
            var material = await materialService.GetAsync(materialId);
            if (material is null)
            {
                continue;
            }

            foreach (var dto in dtos.Where(x => x.MaterialId == materialId))
            {
                dto.MaterialCode = material.Code;
                dto.MaterialName = material.Name;
            }
        }

        var uomIds = dtos
            .Where(x => x.UomId > 0)
            .Select(x => x.UomId)
            .Distinct()
            .ToList();

        foreach (var uomId in uomIds)
        {
            var unit = await unitService.GetAsync(uomId);
            if (unit is null)
            {
                continue;
            }

            foreach (var dto in dtos.Where(x => x.UomId == uomId))
            {
                dto.UomName = unit.Name;
                dto.UomSymbol = unit.Symbol;
            }
        }
    }
}
