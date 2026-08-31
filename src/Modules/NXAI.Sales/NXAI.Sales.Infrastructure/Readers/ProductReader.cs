using NXAI.Product.Application.Contracts.Dtos;
using NXAI.Product.Application.Contracts.Interfaces;
using NXAI.Sales.Domain.Models;
using NXAI.Sales.Domain.Ports;

namespace NXAI.Sales.Infrastructure.Readers;

internal sealed class ProductReader(IProductService productService) : IProductReader
{
    /// <inheritdoc />
    public async Task<ProductRef?> GetAsync(long productId, CancellationToken cancellationToken = default)
    {
        var product = await productService.GetAsync(productId);
        return product is null ? null : Map(product);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyDictionary<long, ProductRef>> GetManyAsync(
        IReadOnlyCollection<long> productIds,
        CancellationToken cancellationToken = default)
    {
        var result = new Dictionary<long, ProductRef>();
        foreach (var productId in productIds.Distinct())
        {
            var product = await productService.GetAsync(productId);
            if (product is not null)
            {
                result[productId] = Map(product);
            }
        }

        return result;
    }

    private static ProductRef Map(ProductDto product) => new()
    {
        Id = product.Id,
        Code = product.Code,
        Name = product.Name,
        Status = product.Status,
        IsSaleable = product.IsSaleable,
        IsStockable = product.IsStockable,
        IsSerialManaged = product.IsSerialManaged,
    };
}
