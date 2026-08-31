using NXAI.Manufacturing.Domain.Aggregates;
using NXAI.Manufacturing.Domain.Queries;

namespace NXAI.Manufacturing.Infrastructure.Queries;

/// <summary>生产工单分页查询 EF 实现。</summary>
internal sealed class WorkOrderQuery(IEfBasicRepository<WorkOrder> repo) : IWorkOrderQuery
{
    /// <inheritdoc />
    public async Task<PagedResult<WorkOrder>> SearchAsync(
        WorkOrderSearchCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        var whereExpr = BuildPredicate(criteria);
        var total = await repo.CountAsync(whereExpr, cancellationToken: cancellationToken);
        if (total == 0)
        {
            return new PagedResult<WorkOrder> { Items = [], Total = 0 };
        }

        var items = await repo
            .Where(whereExpr)
            .OrderByDescending(x => x.Id)
            .Skip(criteria.Skip)
            .Take(criteria.Take)
            .ToListAsync(cancellationToken);

        return new PagedResult<WorkOrder> { Items = items, Total = total };
    }

    /// <summary>根据关键字构建工单号前缀过滤条件。</summary>
    private static Expression<Func<WorkOrder, bool>> BuildPredicate(WorkOrderSearchCriteria input)
    {
        if (string.IsNullOrWhiteSpace(input.Keywords))
        {
            return x => true;
        }

        var keywords = input.Keywords!;
        return x => EF.Functions.Like(x.WorkOrderNo, $"{keywords}%");
    }
}
