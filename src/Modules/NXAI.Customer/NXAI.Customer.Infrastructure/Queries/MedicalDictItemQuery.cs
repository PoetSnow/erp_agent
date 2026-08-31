using NXAI.Customer.Domain.Aggregates;
using NXAI.Customer.Domain.Queries;

namespace NXAI.Customer.Infrastructure.Queries;

internal sealed class MedicalDictItemQuery(IEfBasicRepository<MedicalDictItem> repo) : IMedicalDictItemQuery
{
    /// <inheritdoc />
    public async Task<PagedResult<MedicalDictItem>> SearchAsync(
        MedicalDictItemSearchCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        var whereExpr = BuildPredicate(criteria);
        var total = await repo.CountAsync(whereExpr, cancellationToken: cancellationToken);
        if (total == 0)
        {
            return new PagedResult<MedicalDictItem> { Items = [], Total = 0 };
        }

        var items = await repo
            .Where(whereExpr)
            .OrderByDescending(x => x.Id)
            .Skip(criteria.Skip)
            .Take(criteria.Take)
            .ToListAsync(cancellationToken);

        return new PagedResult<MedicalDictItem> { Items = items, Total = total };
    }

    private static Expression<Func<MedicalDictItem, bool>> BuildPredicate(MedicalDictItemSearchCriteria input)
    {
        var expr = ExpressionCreator.New<MedicalDictItem>();
        if (!string.IsNullOrWhiteSpace(input.DictCode))
        {
            expr = expr.And(x => x.DictCode == input.DictCode);
        }

        if (string.IsNullOrWhiteSpace(input.Keywords))
        {
            return expr;
        }

        var keywords = input.Keywords!;
        return expr.And(x => EF.Functions.Like(x.DictCode, $"{keywords}%") || EF.Functions.Like(x.Label, $"{keywords}%") || EF.Functions.Like(x.Value, $"{keywords}%"));
    }
}
