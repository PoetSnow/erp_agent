using NXAI.Sales.Domain.Aggregates;
using NXAI.Sales.Domain.Queries;

namespace NXAI.Sales.Infrastructure.Queries;

internal sealed class SalesOrderQuery(IEfBasicRepository<SalesOrder> repo) : ISalesOrderQuery
{
    /// <inheritdoc />
    public async Task<PagedResult<SalesOrder>> SearchAsync(
        SalesOrderSearchCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        var whereExpr = BuildPredicate(criteria);
        var total = await repo.CountAsync(whereExpr, cancellationToken: cancellationToken);
        if (total == 0)
        {
            return new PagedResult<SalesOrder> { Items = [], Total = 0 };
        }

        var items = await repo
            .Where(whereExpr)
            .OrderByDescending(x => x.Id)
            .Skip(criteria.Skip)
            .Take(criteria.Take)
            .ToListAsync(cancellationToken);

        return new PagedResult<SalesOrder> { Items = items, Total = total };
    }

    private static Expression<Func<SalesOrder, bool>> BuildPredicate(SalesOrderSearchCriteria input)
    {
        Expression<Func<SalesOrder, bool>> expr = x => !x.IsDeleted;

        if (input.Status.HasValue)
        {
            expr = expr.And(x => x.Status == input.Status.Value);
        }

        return expr;
    }
}
