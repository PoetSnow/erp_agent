using NXAI.Customer.Domain.Aggregates;
using NXAI.Customer.Domain.Queries;

namespace NXAI.Customer.Infrastructure.Queries;

internal sealed class RegulationOutputChannelQuery(IEfBasicRepository<RegulationOutputChannel> repo) : IRegulationOutputChannelQuery
{
    public async Task<PagedResult<RegulationOutputChannel>> SearchAsync(
        RegulationOutputChannelSearchCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        var whereExpr = BuildPredicate(criteria);
        var total = await repo.CountAsync(whereExpr, cancellationToken: cancellationToken);
        if (total == 0)
        {
            return new PagedResult<RegulationOutputChannel> { Items = [], Total = 0 };
        }

        var items = await repo
            .Where(whereExpr)
            .OrderBy(x => x.SortNo)
            .ThenByDescending(x => x.Id)
            .Skip(criteria.Skip)
            .Take(criteria.Take)
            .ToListAsync(cancellationToken);

        return new PagedResult<RegulationOutputChannel> { Items = items, Total = total };
    }

    private static Expression<Func<RegulationOutputChannel, bool>> BuildPredicate(RegulationOutputChannelSearchCriteria input)
    {
        var expr = ExpressionCreator.New<RegulationOutputChannel>();

        if (input.PlatformDefaultOnly)
        {
            expr = expr.And(x => x.CustomerId == null);
        }
        else if (input.CustomerId.HasValue)
        {
            expr = expr.And(x => x.CustomerId == input.CustomerId);
        }

        if (!string.IsNullOrWhiteSpace(input.Keywords))
        {
            var keywords = input.Keywords!;
            expr = expr.And(x => EF.Functions.Like(x.Code, $"{keywords}%") || EF.Functions.Like(x.Name, $"{keywords}%"));
        }

        return expr;
    }
}
