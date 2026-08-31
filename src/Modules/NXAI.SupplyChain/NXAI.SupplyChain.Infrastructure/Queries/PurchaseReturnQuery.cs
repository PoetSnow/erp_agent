using NXAI.SupplyChain.Domain.Aggregates;
using NXAI.SupplyChain.Domain.Queries;

namespace NXAI.SupplyChain.Infrastructure.Queries;

internal sealed class PurchaseReturnQuery(IEfBasicRepository<PurchaseReturn> repo) : IPurchaseReturnQuery
{
    /// <inheritdoc />
    public async Task<PagedResult<PurchaseReturn>> SearchAsync(
        PurchaseReturnSearchCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        Expression<Func<PurchaseReturn, bool>> expr = x => !x.IsDeleted;
        if (criteria.Status.HasValue)
        {
            expr = expr.And(x => x.Status == criteria.Status.Value);
        }

        if (criteria.PurchaseOrderId.HasValue)
        {
            expr = expr.And(x => x.PurchaseOrderId == criteria.PurchaseOrderId.Value);
        }

        var total = await repo.CountAsync(expr, cancellationToken: cancellationToken);
        if (total == 0)
        {
            return new PagedResult<PurchaseReturn> { Items = [], Total = 0 };
        }

        var items = await repo
            .Where(expr)
            .OrderByDescending(x => x.Id)
            .Skip(criteria.Skip)
            .Take(criteria.Take)
            .ToListAsync(cancellationToken);

        return new PagedResult<PurchaseReturn> { Items = items, Total = total };
    }
}
