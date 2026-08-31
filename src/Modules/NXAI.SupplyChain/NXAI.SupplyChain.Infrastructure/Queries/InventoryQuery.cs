using NXAI.SupplyChain.Domain.Entities;
using NXAI.SupplyChain.Domain.Queries;

namespace NXAI.SupplyChain.Infrastructure.Queries;

internal sealed class InventoryQuery(
    IEfBasicRepository<InventoryBalance> balanceRepo,
    IEfBasicRepository<InventorySerial> serialRepo) : IInventoryQuery
{
    /// <inheritdoc />
    public async Task<PagedResult<InventoryBalance>> SearchBalancesAsync(
        InventoryBalanceSearchCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        var whereExpr = BuildBalancePredicate(criteria);
        var total = await balanceRepo.CountAsync(whereExpr, cancellationToken: cancellationToken);
        if (total == 0)
        {
            return new PagedResult<InventoryBalance> { Items = [], Total = 0 };
        }

        var items = await balanceRepo
            .Where(whereExpr)
            .OrderByDescending(x => x.Id)
            .Skip(criteria.Skip)
            .Take(criteria.Take)
            .ToListAsync(cancellationToken);

        return new PagedResult<InventoryBalance> { Items = items, Total = total };
    }

    /// <inheritdoc />
    public async Task<PagedResult<InventorySerial>> SearchSerialsAsync(
        InventorySerialSearchCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        var whereExpr = BuildSerialPredicate(criteria);
        var total = await serialRepo.CountAsync(whereExpr, cancellationToken: cancellationToken);
        if (total == 0)
        {
            return new PagedResult<InventorySerial> { Items = [], Total = 0 };
        }

        var items = await serialRepo
            .Where(whereExpr)
            .OrderByDescending(x => x.Id)
            .Skip(criteria.Skip)
            .Take(criteria.Take)
            .ToListAsync(cancellationToken);

        return new PagedResult<InventorySerial> { Items = items, Total = total };
    }

    private static Expression<Func<InventoryBalance, bool>> BuildBalancePredicate(InventoryBalanceSearchCriteria input)
    {
        Expression<Func<InventoryBalance, bool>> expr = x => true;
        if (input.WarehouseId.HasValue)
        {
            expr = expr.And(x => x.WarehouseId == input.WarehouseId.Value);
        }

        if (input.MaterialId.HasValue)
        {
            expr = expr.And(x => x.MaterialId == input.MaterialId.Value);
        }

        if (input.ProductId.HasValue)
        {
            expr = expr.And(x => x.ProductId == input.ProductId.Value);
        }

        return expr;
    }

    private static Expression<Func<InventorySerial, bool>> BuildSerialPredicate(InventorySerialSearchCriteria input)
    {
        Expression<Func<InventorySerial, bool>> expr = x => true;
        if (input.WarehouseId.HasValue)
        {
            expr = expr.And(x => x.WarehouseId == input.WarehouseId.Value);
        }

        if (input.MaterialId.HasValue)
        {
            expr = expr.And(x => x.MaterialId == input.MaterialId.Value);
        }

        if (input.ProductId.HasValue)
        {
            expr = expr.And(x => x.ProductId == input.ProductId.Value);
        }

        if (input.Status.HasValue)
        {
            expr = expr.And(x => x.Status == input.Status.Value);
        }

        if (!string.IsNullOrWhiteSpace(input.Keywords))
        {
            var keywords = input.Keywords!;
            expr = expr.And(x => EF.Functions.Like(x.SerialNo, $"{keywords}%"));
        }

        return expr;
    }
}
