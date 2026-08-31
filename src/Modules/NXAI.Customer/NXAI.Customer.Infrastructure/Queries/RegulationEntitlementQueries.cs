using NXAI.Customer.Domain.Aggregates;
using NXAI.Customer.Domain.Queries;

namespace NXAI.Customer.Infrastructure.Queries;

internal sealed class RegulationEntitlementSkuQuery(IEfBasicRepository<RegulationEntitlementSku> repo) : IRegulationEntitlementSkuQuery
{
    public async Task<PagedResult<RegulationEntitlementSku>> SearchAsync(
        RegulationEntitlementSkuSearchCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        var whereExpr = BuildPredicate(criteria);
        var total = await repo.CountAsync(whereExpr, cancellationToken: cancellationToken);
        if (total == 0)
        {
            return new PagedResult<RegulationEntitlementSku> { Items = [], Total = 0 };
        }

        var items = await repo
            .Where(whereExpr)
            .OrderBy(x => x.SortNo)
            .ThenByDescending(x => x.Id)
            .Skip(criteria.Skip)
            .Take(criteria.Take)
            .ToListAsync(cancellationToken);

        return new PagedResult<RegulationEntitlementSku> { Items = items, Total = total };
    }

    private static Expression<Func<RegulationEntitlementSku, bool>> BuildPredicate(RegulationEntitlementSkuSearchCriteria input)
    {
        var expr = ExpressionCreator.New<RegulationEntitlementSku>().And(x => !x.IsDeleted);

        if (input.Status.HasValue)
        {
            expr = expr.And(x => x.Status == input.Status.Value);
        }

        if (input.SkuScope is > 0)
        {
            expr = expr.And(x => x.SkuScope == input.SkuScope.Value);
        }

        if (!string.IsNullOrWhiteSpace(input.Keywords))
        {
            var keywords = input.Keywords!;
            expr = expr.And(x => EF.Functions.Like(x.Code, $"{keywords}%") || EF.Functions.Like(x.Name, $"{keywords}%"));
        }

        return expr;
    }
}

internal sealed class RegulationEntitlementOrderQuery(IEfBasicRepository<RegulationEntitlementOrder> repo) : IRegulationEntitlementOrderQuery
{
    public async Task<PagedResult<RegulationEntitlementOrder>> SearchAsync(
        RegulationEntitlementOrderSearchCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        var whereExpr = BuildPredicate(criteria);
        var total = await repo.CountAsync(whereExpr, cancellationToken: cancellationToken);
        if (total == 0)
        {
            return new PagedResult<RegulationEntitlementOrder> { Items = [], Total = 0 };
        }

        var items = await repo
            .Where(whereExpr)
            .OrderByDescending(x => x.CreateTime)
            .ThenByDescending(x => x.Id)
            .Skip(criteria.Skip)
            .Take(criteria.Take)
            .ToListAsync(cancellationToken);

        return new PagedResult<RegulationEntitlementOrder> { Items = items, Total = total };
    }

    private static Expression<Func<RegulationEntitlementOrder, bool>> BuildPredicate(RegulationEntitlementOrderSearchCriteria input)
    {
        var expr = ExpressionCreator.New<RegulationEntitlementOrder>();

        if (input.CustomerId.HasValue)
        {
            expr = expr.And(x => x.CustomerId == input.CustomerId);
        }

        if (input.Status.HasValue)
        {
            expr = expr.And(x => x.Status == input.Status);
        }

        if (!string.IsNullOrWhiteSpace(input.Keywords))
        {
            var keywords = input.Keywords!;
            expr = expr.And(x => EF.Functions.Like(x.OrderNo, $"{keywords}%"));
        }

        return expr;
    }
}

internal sealed class RegulationEntitlementGrantQuery(IEfBasicRepository<RegulationEntitlementGrant> repo) : IRegulationEntitlementGrantQuery
{
    public async Task<PagedResult<RegulationEntitlementGrant>> SearchAsync(
        RegulationEntitlementGrantSearchCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        var whereExpr = BuildPredicate(criteria);
        var total = await repo.CountAsync(whereExpr, cancellationToken: cancellationToken);
        if (total == 0)
        {
            return new PagedResult<RegulationEntitlementGrant> { Items = [], Total = 0 };
        }

        var items = await repo
            .Where(whereExpr)
            .OrderByDescending(x => x.CreateTime)
            .ThenByDescending(x => x.Id)
            .Skip(criteria.Skip)
            .Take(criteria.Take)
            .ToListAsync(cancellationToken);

        return new PagedResult<RegulationEntitlementGrant> { Items = items, Total = total };
    }

    private static Expression<Func<RegulationEntitlementGrant, bool>> BuildPredicate(RegulationEntitlementGrantSearchCriteria input)
    {
        var expr = ExpressionCreator.New<RegulationEntitlementGrant>();

        if (input.CustomerId.HasValue)
        {
            expr = expr.And(x => x.CustomerId == input.CustomerId);
        }

        if (input.Status.HasValue)
        {
            expr = expr.And(x => x.Status == input.Status);
        }

        return expr;
    }
}
