using NXAI.Customer.Domain.Aggregates;
using NXAI.Customer.Domain.Queries;

namespace NXAI.Customer.Infrastructure.Queries;

internal sealed class RegulationStrategyQuery(IEfBasicRepository<RegulationStrategy> repo) : IRegulationStrategyQuery
{
    public async Task<PagedResult<RegulationStrategy>> SearchAsync(
        RegulationStrategySearchCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        if (criteria.Take <= 0)
        {
            return new PagedResult<RegulationStrategy> { Items = [], Total = 0 };
        }

        var predicate = BuildPredicate(criteria);
        var total = await repo.CountAsync(predicate, cancellationToken: cancellationToken);
        var items = await repo.Where(predicate)
            .OrderByDescending(x => x.ModifyTime)
            .Skip(criteria.Skip)
            .Take(criteria.Take)
            .ToListAsync(cancellationToken);

        return new PagedResult<RegulationStrategy> { Items = items, Total = total };
    }

    private static Expression<Func<RegulationStrategy, bool>> BuildPredicate(RegulationStrategySearchCriteria input)
    {
        var expr = ExpressionCreator.New<RegulationStrategy>().And(x => !x.IsDeleted);
        if (!input.Keywords.IsNullOrWhiteSpace())
        {
            var kw = input.Keywords.Trim();
            expr = expr.And(x => x.Code.Contains(kw) || x.Name.Contains(kw));
        }

        if (input.CustomerId is > 0)
        {
            expr = expr.And(x => x.CustomerId == input.CustomerId.Value);
        }

        if (input.ScopeType is > 0)
        {
            expr = expr.And(x => x.ScopeType == input.ScopeType.Value);
        }

        if (input.PipelineType is > 0)
        {
            expr = expr.And(x => x.PipelineType == input.PipelineType.Value);
        }

        return expr;
    }
}

internal sealed class RegulationMatchRuleQuery(IEfBasicRepository<RegulationMatchRule> repo) : IRegulationMatchRuleQuery
{
    public async Task<PagedResult<RegulationMatchRule>> SearchAsync(
        RegulationMatchRuleSearchCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        if (criteria.Take <= 0 || criteria.StrategyId <= 0)
        {
            return new PagedResult<RegulationMatchRule> { Items = [], Total = 0 };
        }

        var predicate = ExpressionCreator.New<RegulationMatchRule>()
            .And(x => !x.IsDeleted && x.StrategyId == criteria.StrategyId);
        var total = await repo.CountAsync(predicate, cancellationToken: cancellationToken);
        var items = await repo.Where(predicate)
            .OrderBy(x => x.Priority)
            .Skip(criteria.Skip)
            .Take(criteria.Take)
            .ToListAsync(cancellationToken);

        return new PagedResult<RegulationMatchRule> { Items = items, Total = total };
    }
}
