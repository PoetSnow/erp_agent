using NXAI.SupplyChain.Domain.Aggregates;
using NXAI.SupplyChain.Domain.Queries;

namespace NXAI.SupplyChain.Infrastructure.Queries;

internal sealed class PurchaseOrderQuery(IEfBasicRepository<PurchaseOrder> repo) : IPurchaseOrderQuery
{
    /// <inheritdoc />
    public async Task<PagedResult<PurchaseOrder>> SearchAsync(
        PurchaseOrderSearchCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        var whereExpr = BuildPredicate(criteria);
        var total = await repo.CountAsync(whereExpr, cancellationToken: cancellationToken);
        if (total == 0)
        {
            return new PagedResult<PurchaseOrder> { Items = [], Total = 0 };
        }

        var items = await repo
            .Where(whereExpr)
            .OrderByDescending(x => x.Id)
            .Skip(criteria.Skip)
            .Take(criteria.Take)
            .ToListAsync(cancellationToken);

        return new PagedResult<PurchaseOrder> { Items = items, Total = total };
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<PurchasePriceHistoryRow>> ListPriceHistoryAsync(
        long? materialId,
        long? productId,
        int take,
        CancellationToken cancellationToken = default)
    {
        take = Math.Clamp(take, 1, 100);
        if (!materialId.HasValue && !productId.HasValue)
        {
            return [];
        }

        // 排除作废；含草稿便于看询价痕迹，但比价优先看有单价的行
        var query = repo
            .Where(o => !o.IsDeleted && o.Status != PurchaseOrder.CancelledStatus)
            .SelectMany(
                o => o.Lines.Where(l =>
                    !l.IsDeleted
                    && l.UnitPrice != null
                    && ((materialId.HasValue
                         && l.LineType == PurchaseOrderLine.LineTypeMaterial
                         && l.MaterialId == materialId)
                        || (productId.HasValue
                            && l.LineType == PurchaseOrderLine.LineTypeProduct
                            && l.ProductId == productId))),
                (o, l) => new PurchasePriceHistoryRow
                {
                    PurchaseOrderId = o.Id,
                    OrderNo = o.OrderNo,
                    SupplierId = o.SupplierId,
                    OrderDate = o.OrderDate,
                    Status = o.Status,
                    LineType = l.LineType,
                    MaterialId = l.MaterialId,
                    ProductId = l.ProductId,
                    Qty = l.Qty,
                    UnitPrice = l.UnitPrice
                });

        return await query
            .OrderByDescending(x => x.OrderDate)
            .ThenByDescending(x => x.PurchaseOrderId)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    private static Expression<Func<PurchaseOrder, bool>> BuildPredicate(PurchaseOrderSearchCriteria input)
    {
        Expression<Func<PurchaseOrder, bool>> expr = x => true;

        if (input.Status.HasValue)
        {
            expr = expr.And(x => x.Status == input.Status.Value);
        }

        if (input.SupplierId.HasValue)
        {
            expr = expr.And(x => x.SupplierId == input.SupplierId.Value);
        }

        if (!string.IsNullOrWhiteSpace(input.Keywords))
        {
            var keywords = input.Keywords!;
            expr = expr.And(x => EF.Functions.Like(x.OrderNo, $"{keywords}%"));
        }

        return expr;
    }
}
