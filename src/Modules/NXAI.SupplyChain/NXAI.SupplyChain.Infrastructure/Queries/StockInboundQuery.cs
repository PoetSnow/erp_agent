using NXAI.SupplyChain.Domain.Aggregates;
using NXAI.SupplyChain.Domain.Queries;

namespace NXAI.SupplyChain.Infrastructure.Queries;

internal sealed class StockInboundQuery(IEfBasicRepository<StockInbound> repo) : IStockInboundQuery
{
    /// <inheritdoc />
    public async Task<PagedResult<StockInbound>> SearchAsync(
        StockInboundSearchCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        var whereExpr = BuildPredicate(criteria);
        var total = await repo.CountAsync(whereExpr, cancellationToken: cancellationToken);
        if (total == 0)
        {
            return new PagedResult<StockInbound> { Items = [], Total = 0 };
        }

        var items = await repo
            .Where(whereExpr)
            .OrderByDescending(x => x.Id)
            .Skip(criteria.Skip)
            .Take(criteria.Take)
            .ToListAsync(cancellationToken);

        return new PagedResult<StockInbound> { Items = items, Total = total };
    }

    private static Expression<Func<StockInbound, bool>> BuildPredicate(StockInboundSearchCriteria input)
    {
        Expression<Func<StockInbound, bool>> expr = x => true;

        if (input.Status.HasValue)
        {
            expr = expr.And(x => x.Status == input.Status.Value);
        }

        if (input.PurchaseOrderId.HasValue)
        {
            expr = expr.And(x => x.PurchaseOrderId == input.PurchaseOrderId.Value);
        }

        if (input.WarehouseId.HasValue)
        {
            expr = expr.And(x => x.WarehouseId == input.WarehouseId.Value);
        }

        if (input.InboundType.HasValue)
        {
            expr = expr.And(x => x.InboundType == input.InboundType.Value);
        }

        if (input.WorkOrderId.HasValue)
        {
            expr = expr.And(x => x.WorkOrderId == input.WorkOrderId.Value);
        }

        if (!string.IsNullOrWhiteSpace(input.Keywords))
        {
            var keywords = input.Keywords!;
            expr = expr.And(x => EF.Functions.Like(x.InboundNo, $"{keywords}%"));
        }

        return expr;
    }
}
