using NXAI.Manufacturing.Domain.Models;
using NXAI.Manufacturing.Domain.Ports;
using NXAI.Product.Application.Contracts.Interfaces;
using NXAI.Shared.Application.Contracts.Dtos;

namespace NXAI.Manufacturing.Infrastructure.Readers;

/// <summary>BOM 主数据 Reader，委托 Product 模块服务。</summary>
internal sealed class BomReader(IBomService bomService, IBomLineService bomLineService) : IBomReader
{
    /// <inheritdoc />
    public async Task<BomHeaderRef?> GetHeaderAsync(long bomId, CancellationToken cancellationToken = default)
    {
        var bom = await bomService.GetAsync(bomId);
        return bom is null
            ? null
            : new BomHeaderRef
            {
                Id = bom.Id,
                BomType = bom.BomType,
                OutputProductId = bom.OutputProductId ?? 0,
            };
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<BomMaterialLineRef>> GetMaterialLinesAsync(
        long bomId,
        CancellationToken cancellationToken = default)
    {
        var page = await bomLineService.GetPagedAsync(new SearchPagedDto
        {
            PageIndex = 1,
            PageSize = 500,
            Keywords = bomId.ToString(),
        });

        return page.List
            .Where(x => x.BomId == bomId)
            .OrderBy(x => x.SortNo)
            .Select(x => new BomMaterialLineRef
            {
                Id = x.Id,
                BomId = x.BomId,
                LineType = x.LineType,
                MaterialId = x.MaterialId,
                IsOptional = x.IsOptional,
                MaterialCode = x.MaterialCode ?? string.Empty,
                MaterialName = x.MaterialName ?? string.Empty,
                Qty = x.Qty,
                LossRate = x.LossRate,
                UomId = x.UomId,
                SortNo = x.SortNo,
            })
            .ToList();
    }
}
