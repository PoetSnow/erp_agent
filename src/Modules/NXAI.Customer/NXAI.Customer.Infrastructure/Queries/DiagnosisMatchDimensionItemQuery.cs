using NXAI.Customer.Domain.Aggregates;
using NXAI.Customer.Domain.Queries;

namespace NXAI.Customer.Infrastructure.Queries;

internal sealed class DiagnosisMatchDimensionItemQuery(IEfBasicRepository<DiagnosisMatchDimensionItem> repo) : IDiagnosisMatchDimensionItemQuery
{
    /// <inheritdoc />
    public async Task<PagedResult<DiagnosisMatchDimensionItem>> SearchAsync(
        DiagnosisMatchDimensionItemSearchCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        var whereExpr = BuildPredicate(criteria);
        var total = await repo.CountAsync(whereExpr, cancellationToken: cancellationToken);
        if (total == 0)
        {
            return new PagedResult<DiagnosisMatchDimensionItem> { Items = [], Total = 0 };
        }

        var items = await repo
            .Where(whereExpr)
            .OrderByDescending(x => x.Id)
            .Skip(criteria.Skip)
            .Take(criteria.Take)
            .ToListAsync(cancellationToken);

        return new PagedResult<DiagnosisMatchDimensionItem> { Items = items, Total = total };
    }

    private static Expression<Func<DiagnosisMatchDimensionItem, bool>> BuildPredicate(DiagnosisMatchDimensionItemSearchCriteria input)
    {
        var expr = ExpressionCreator.New<DiagnosisMatchDimensionItem>();
        if (input.MatchDimensionId is > 0)
        {
            expr = expr.And(x => x.MatchDimensionId == input.MatchDimensionId.Value);
        }

        if (string.IsNullOrWhiteSpace(input.Keywords))
        {
            return expr;
        }

        var keywords = input.Keywords!;
        return expr.And(x => EF.Functions.Like(x.Code, $"{keywords}%") || EF.Functions.Like(x.Name, $"{keywords}%"));
    }
}
