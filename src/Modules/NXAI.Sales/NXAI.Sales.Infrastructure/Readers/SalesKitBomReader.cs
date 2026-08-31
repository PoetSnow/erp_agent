using NXAI.Product.Application.Contracts.Interfaces;
using NXAI.Sales.Domain.Models;
using NXAI.Sales.Domain.Ports;

namespace NXAI.Sales.Infrastructure.Readers;

internal sealed class SalesKitBomReader(IBomService bomService, IBomLineService bomLineService) : ISalesKitBomReader
{
    /// <inheritdoc />
    public async Task<SalesKitBomHeaderRef?> GetHeaderAsync(long salesKitBomId, CancellationToken cancellationToken = default)
    {
        var bom = await bomService.GetAsync(salesKitBomId);
        return bom is null
            ? null
            : new SalesKitBomHeaderRef
            {
                Id = bom.Id,
                BomType = bom.BomType,
                Code = bom.Code,
                Name = bom.Name,
                Version = bom.Version,
                Status = bom.Status,
            };
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<SalesKitBomLineRef>> GetLinesAsync(
        long salesKitBomId,
        CancellationToken cancellationToken = default)
    {
        var page = await bomLineService.GetPagedAsync(new SearchPagedDto
        {
            PageIndex = 1,
            PageSize = 500,
            Keywords = salesKitBomId.ToString(),
        });

        return page.List
            .Where(x => !x.IsOptional && x.ProductId is > 0)
            .OrderBy(x => x.SortNo)
            .ThenBy(x => x.Id)
            .Select(x => new SalesKitBomLineRef
            {
                BomLineId = x.Id,
                ProductId = x.ProductId!.Value,
                Qty = x.Qty,
                UomId = x.UomId,
            })
            .ToList();
    }
}
