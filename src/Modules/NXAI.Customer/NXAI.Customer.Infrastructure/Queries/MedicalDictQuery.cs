using NXAI.Customer.Domain.Aggregates;
using NXAI.Customer.Domain.Queries;

namespace NXAI.Customer.Infrastructure.Queries;

internal sealed class MedicalDictQuery(IEfBasicRepository<MedicalDict> repo) : IMedicalDictQuery
{
    /// <inheritdoc />
    public async Task<PagedResult<MedicalDict>> SearchAsync(
        MedicalDictSearchCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        var whereExpr = BuildPredicate(criteria);
        var total = await repo.CountAsync(whereExpr, cancellationToken: cancellationToken);
        if (total == 0)
        {
            return new PagedResult<MedicalDict> { Items = [], Total = 0 };
        }

        var items = await repo
            .Where(whereExpr)
            .OrderByDescending(x => x.Id)
            .Skip(criteria.Skip)
            .Take(criteria.Take)
            .ToListAsync(cancellationToken);

        return new PagedResult<MedicalDict> { Items = items, Total = total };
    }

    private static Expression<Func<MedicalDict, bool>> BuildPredicate(MedicalDictSearchCriteria input)
    {
        var expr = ExpressionCreator.New<MedicalDict>();

        if (!string.IsNullOrWhiteSpace(input.Modality))
        {
            var modality = input.Modality.Trim();
            expr = expr.And(x => x.Modality == modality);
        }

        if (input.Status.HasValue)
        {
            expr = expr.And(x => x.Status == input.Status.Value);
        }

        if (!string.IsNullOrWhiteSpace(input.Keywords))
        {
            var keywords = input.Keywords!;
            expr = expr.And(x => EF.Functions.Like(x.Code, $"{keywords}%") || EF.Functions.Like(x.Name, $"{keywords}%"));
        }

        return expr;
    }
}
