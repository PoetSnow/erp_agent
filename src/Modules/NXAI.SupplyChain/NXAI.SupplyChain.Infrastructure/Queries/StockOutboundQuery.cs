using NXAI.SupplyChain.Domain.Aggregates;
using NXAI.SupplyChain.Domain.Queries;

namespace NXAI.SupplyChain.Infrastructure.Queries;

internal sealed class StockOutboundQuery(IEfBasicRepository<StockOutbound> repo) : IStockOutboundQuery
{
    /// <inheritdoc />
    public async Task<PagedResult<StockOutbound>> SearchAsync(
        StockOutboundSearchCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        Expression<Func<StockOutbound, bool>> expr = x => !x.IsDeleted;
        if (criteria.Status.HasValue)
        {
            expr = expr.And(x => x.Status == criteria.Status.Value);
        }

        if (criteria.SalesOrderId.HasValue)
        {
            expr = expr.And(x => x.SalesOrderId == criteria.SalesOrderId.Value);
        }

        var total = await repo.CountAsync(expr, cancellationToken: cancellationToken);
        if (total == 0)
        {
            return new PagedResult<StockOutbound> { Items = [], Total = 0 };
        }

        var items = await repo
            .Where(expr)
            .OrderByDescending(x => x.Id)
            .Skip(criteria.Skip)
            .Take(criteria.Take)
            .ToListAsync(cancellationToken);

        return new PagedResult<StockOutbound> { Items = items, Total = total };
    }

    /// <inheritdoc />
    public Task<bool> HasActiveOutboundForSalesOrderAsync(long salesOrderId, CancellationToken cancellationToken = default) =>
        repo
            .Where(x => !x.IsDeleted
                && x.SalesOrderId == salesOrderId
                && (x.Status == StockOutbound.StatusDraft || x.Status == StockOutbound.StatusPosted))
            .AnyAsync(cancellationToken);
}
