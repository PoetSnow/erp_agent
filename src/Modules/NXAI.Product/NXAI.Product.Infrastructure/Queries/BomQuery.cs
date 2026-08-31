using NXAI.Product.Domain.Aggregates;
using NXAI.Product.Domain.Queries;

namespace NXAI.Product.Infrastructure.Queries;

internal sealed class BomQuery(IEfBasicRepository<Bom> repo) : IBomQuery
{
    /// <inheritdoc />
    public async Task<PagedResult<Bom>> SearchAsync(
        BomSearchCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        var whereExpr = BuildPredicate(criteria);
        var total = await repo.CountAsync(whereExpr, cancellationToken: cancellationToken);
        if (total == 0)
        {
            return new PagedResult<Bom> { Items = [], Total = 0 };
        }

        var items = await repo
            .Where(whereExpr)
            .OrderByDescending(x => x.Id)
            .Skip(criteria.Skip)
            .Take(criteria.Take)
            .ToListAsync(cancellationToken);

        return new PagedResult<Bom> { Items = items, Total = total };
    }

    private static Expression<Func<Bom, bool>> BuildPredicate(BomSearchCriteria input)
    {
        var creator = ExpressionCreator.New<Bom>();

        if (input.BomType.HasValue)
        {
            creator = creator.And(x => x.BomType == input.BomType.Value);
        }

        if (string.IsNullOrWhiteSpace(input.Keywords))
        {
            return creator;
        }

        var keywords = input.Keywords!;
        return creator.And(x => EF.Functions.Like(x.Code, $"{keywords}%")
                              || EF.Functions.Like(x.Name, $"{keywords}%"));
    }
}
