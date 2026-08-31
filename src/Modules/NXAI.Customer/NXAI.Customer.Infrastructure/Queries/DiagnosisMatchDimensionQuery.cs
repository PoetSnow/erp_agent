using NXAI.Customer.Domain.Aggregates;
using NXAI.Customer.Domain.Queries;

namespace NXAI.Customer.Infrastructure.Queries;

internal sealed class DiagnosisMatchDimensionQuery(IEfBasicRepository<DiagnosisMatchDimension> repo) : IDiagnosisMatchDimensionQuery
{
    /// <inheritdoc />
    public async Task<PagedResult<DiagnosisMatchDimension>> SearchAsync(
        DiagnosisMatchDimensionSearchCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        var whereExpr = BuildPredicate(criteria);
        var total = await repo.CountAsync(whereExpr, cancellationToken: cancellationToken);
        if (total == 0)
        {
            return new PagedResult<DiagnosisMatchDimension> { Items = [], Total = 0 };
        }

        var items = await repo
            .Where(whereExpr)
            .OrderByDescending(x => x.Id)
            .Skip(criteria.Skip)
            .Take(criteria.Take)
            .ToListAsync(cancellationToken);

        return new PagedResult<DiagnosisMatchDimension> { Items = items, Total = total };
    }

    private static Expression<Func<DiagnosisMatchDimension, bool>> BuildPredicate(DiagnosisMatchDimensionSearchCriteria input)
    {
        if (string.IsNullOrWhiteSpace(input.Keywords))
        {
            return x => true;
        }

        var keywords = input.Keywords!;
        return ExpressionCreator
            .New<DiagnosisMatchDimension>()
            .And(x => EF.Functions.Like(x.Code, $"{keywords}%") || EF.Functions.Like(x.Name, $"{keywords}%"));
    }
}
