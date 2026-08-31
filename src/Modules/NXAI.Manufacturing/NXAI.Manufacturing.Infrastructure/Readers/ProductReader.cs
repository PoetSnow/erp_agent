using NXAI.Manufacturing.Domain.Models;
using NXAI.Manufacturing.Domain.Ports;
using NXAI.Product.Application.Contracts.Interfaces;

namespace NXAI.Manufacturing.Infrastructure.Readers;

/// <summary>成品主数据 Reader，委托 Product 模块服务。</summary>
internal sealed class ProductReader(IProductService productService) : IProductReader
{
    /// <inheritdoc />
    public async Task<ProductRef?> GetAsync(long productId, CancellationToken cancellationToken = default)
    {
        var product = await productService.GetAsync(productId);
        return product is null
            ? null
            : new ProductRef
            {
                Id = product.Id,
                Code = product.Code,
                Status = product.Status,
                IsProducible = product.IsProducible,
                IsStockable = product.IsStockable,
                SupplySource = product.SupplySource,
                BaseUomId = product.BaseUomId,
            };
    }
}
