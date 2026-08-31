using NXAI.Product.Domain.Aggregates;
using NXAI.Product.Domain.Queries;

namespace NXAI.Product.Infrastructure.Queries;

internal sealed class BomLineQuery(IEfBasicRepository<BomLine> repo) : IBomLineQuery
{
    /// <inheritdoc />
    public async Task<PagedResult<BomLine>> SearchAsync(
        BomLineSearchCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        var whereExpr = BuildPredicate(criteria);
        var total = await repo.CountAsync(whereExpr, cancellationToken: cancellationToken);
        if (total == 0)
        {
            return new PagedResult<BomLine> { Items = [], Total = 0 };
        }

        var items = await repo
            .Where(whereExpr)
            .OrderBy(x => x.SortNo)
            .ThenByDescending(x => x.Id)
            .Skip(criteria.Skip)
            .Take(criteria.Take)
            .ToListAsync(cancellationToken);

        return new PagedResult<BomLine> { Items = items, Total = total };
    }

    private static Expression<Func<BomLine, bool>> BuildPredicate(BomLineSearchCriteria input)
    {
        if (string.IsNullOrWhiteSpace(input.Keywords))
        {
            return x => true;
        }

        if (long.TryParse(input.Keywords, out var bomId))
        {
            return x => x.BomId == bomId;
        }

        return x => true;
    }
}
