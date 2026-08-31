using Microsoft.EntityFrameworkCore;
using NXAI.Infra.Repository;
using NXAI.Manufacturing.Domain.Aggregates;
using NXAI.Manufacturing.Domain.Ports;

namespace NXAI.Manufacturing.Infrastructure.Allocators;

/// <summary>生产 Unit 成品 SN 分配器（按日递增序号）。</summary>
internal sealed class ProductUnitSnAllocator(IEfBasicRepository<ProductUnit> productUnitRepo) : IProductUnitSnAllocator
{
    /// <inheritdoc />
    public async Task<string> AllocateAsync(CancellationToken cancellationToken = default)
    {
        var prefix = $"PU{DateTime.Now:yyyyMMdd}";
        var count = await productUnitRepo.CountAsync(
            x => x.ProductSn != null && EF.Functions.Like(x.ProductSn!, $"{prefix}%"),
            writeDb: true,
            cancellationToken: cancellationToken);
        return $"{prefix}{(count + 1):0000}";
    }
}
