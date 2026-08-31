using NXAI.Manufacturing.Domain.Aggregates;
using NXAI.Manufacturing.Domain.Queries;

namespace NXAI.Manufacturing.Infrastructure.Queries;

/// <summary>生产 Unit 分页查询 EF 实现。</summary>
internal sealed class ProductUnitQuery(IEfBasicRepository<ProductUnit> repo) : IProductUnitQuery
{
    /// <inheritdoc />
    public async Task<PagedResult<ProductUnit>> SearchAsync(
        ProductUnitSearchCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        var whereExpr = BuildPredicate(criteria);
        var total = await repo.CountAsync(whereExpr, cancellationToken: cancellationToken);
        if (total == 0)
        {
            return new PagedResult<ProductUnit> { Items = [], Total = 0 };
        }

        var items = await repo
            .Where(whereExpr)
            .OrderByDescending(x => x.Id)
            .Skip(criteria.Skip)
            .Take(criteria.Take)
            .ToListAsync(cancellationToken);

        return new PagedResult<ProductUnit> { Items = items, Total = total };
    }

    /// <summary>根据关键字构建成品 SN 前缀过滤条件。</summary>
    private static Expression<Func<ProductUnit, bool>> BuildPredicate(ProductUnitSearchCriteria input)
    {
        Expression<Func<ProductUnit, bool>> expr = x => !x.IsDeleted;

        if (!string.IsNullOrWhiteSpace(input.Keywords))
        {
            var keywords = input.Keywords!;
            expr = expr.And(x => x.ProductSn != null && EF.Functions.Like(x.ProductSn, $"{keywords}%"));
        }

        return expr;
    }
}
