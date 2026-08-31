using Microsoft.EntityFrameworkCore;
using NXAI.Manufacturing.Domain.Aggregates;
using NXAI.Manufacturing.Domain.Queries;

namespace NXAI.Manufacturing.Infrastructure.Queries;

/// <summary>
/// <see cref="IMaterialReturnQuery"/> 的 EF 实现。
/// </summary>
/// <param name="repo">退料单 EF 仓储。</param>
internal sealed class MaterialReturnQuery(IEfBasicRepository<MaterialReturn> repo) : IMaterialReturnQuery
{
    /// <inheritdoc />
    public async Task<PagedResult<MaterialReturn>> SearchAsync(
        MaterialReturnSearchCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        Expression<Func<MaterialReturn, bool>> expr = x => !x.IsDeleted;
        if (criteria.Status.HasValue)
        {
            expr = expr.And(x => x.Status == criteria.Status.Value);
        }

        if (criteria.WorkOrderId.HasValue)
        {
            expr = expr.And(x => x.WorkOrderId == criteria.WorkOrderId.Value);
        }

        if (!string.IsNullOrWhiteSpace(criteria.Keywords))
        {
            var keywords = criteria.Keywords!;
            expr = expr.And(x => EF.Functions.Like(x.ReturnNo, $"{keywords}%"));
        }

        var total = await repo.CountAsync(expr, cancellationToken: cancellationToken);
        if (total == 0)
        {
            return new PagedResult<MaterialReturn> { Items = [], Total = 0 };
        }

        var items = await repo
            .Where(expr)
            .OrderByDescending(x => x.Id)
            .Skip(criteria.Skip)
            .Take(criteria.Take)
            .ToListAsync(cancellationToken);

        return new PagedResult<MaterialReturn> { Items = items, Total = total };
    }
}
