using NXAI.Manufacturing.Domain.Aggregates;
using NXAI.Manufacturing.Domain.Queries;

namespace NXAI.Manufacturing.Infrastructure.Queries;

/// <summary>领料单分页查询 EF 实现。</summary>
internal sealed class WorkOrderIssueQuery(IEfBasicRepository<WorkOrderIssue> repo) : IWorkOrderIssueQuery
{
    /// <inheritdoc />
    public async Task<PagedResult<WorkOrderIssue>> SearchAsync(
        WorkOrderIssueSearchCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        var whereExpr = BuildPredicate(criteria);
        var total = await repo.CountAsync(whereExpr, cancellationToken: cancellationToken);
        if (total == 0)
        {
            return new PagedResult<WorkOrderIssue> { Items = [], Total = 0 };
        }

        var items = await repo
            .Where(whereExpr)
            .OrderByDescending(x => x.Id)
            .Skip(criteria.Skip)
            .Take(criteria.Take)
            .ToListAsync(cancellationToken);

        return new PagedResult<WorkOrderIssue> { Items = items, Total = total };
    }

    /// <summary>根据状态、工单 Id 与关键字构建过滤条件。</summary>
    private static Expression<Func<WorkOrderIssue, bool>> BuildPredicate(WorkOrderIssueSearchCriteria input)
    {
        Expression<Func<WorkOrderIssue, bool>> expr = x => !x.IsDeleted;

        if (input.Status.HasValue)
        {
            expr = expr.And(x => x.Status == input.Status.Value);
        }

        if (input.WorkOrderId.HasValue)
        {
            expr = expr.And(x => x.WorkOrderId == input.WorkOrderId.Value);
        }

        if (!string.IsNullOrWhiteSpace(input.Keywords))
        {
            var keywords = input.Keywords!;
            expr = expr.And(x => EF.Functions.Like(x.IssueNo, $"{keywords}%"));
        }

        return expr;
    }
}
