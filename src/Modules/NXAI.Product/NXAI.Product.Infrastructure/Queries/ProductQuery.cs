using NXAI.Product.Domain.Queries;
using ProductEntity = NXAI.Product.Domain.Aggregates.Product;

namespace NXAI.Product.Infrastructure.Queries;

internal sealed class ProductQuery(IEfBasicRepository<ProductEntity> repo) : IProductQuery
{
    /// <inheritdoc />
    public async Task<PagedResult<ProductEntity>> SearchAsync(
        ProductSearchCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        var whereExpr = BuildPredicate(criteria);
        var total = await repo.CountAsync(whereExpr, cancellationToken: cancellationToken);
        if (total == 0)
        {
            return new PagedResult<ProductEntity> { Items = [], Total = 0 };
        }

        var items = await repo
            .Where(whereExpr)
            .OrderByDescending(x => x.Id)
            .Skip(criteria.Skip)
            .Take(criteria.Take)
            .ToListAsync(cancellationToken);

        return new PagedResult<ProductEntity> { Items = items, Total = total };
    }

    private static Expression<Func<ProductEntity, bool>> BuildPredicate(ProductSearchCriteria input)
    {
        if (string.IsNullOrWhiteSpace(input.Keywords))
        {
            return x => true;
        }

        var keywords = input.Keywords!;
        return ExpressionCreator
            .New<ProductEntity>()
            .And(x => EF.Functions.Like(x.Code, $"%{keywords}%")
                      || EF.Functions.Like(x.Name, $"%{keywords}%"));
    }
}
