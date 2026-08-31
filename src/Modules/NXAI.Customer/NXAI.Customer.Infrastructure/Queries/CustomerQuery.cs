using NXAI.Customer.Domain.Aggregates;
using NXAI.Customer.Domain.Queries;

namespace NXAI.Customer.Infrastructure.Queries;

internal sealed class CustomerQuery(IEfBasicRepository<CustomerProfile> repo) : ICustomerQuery
{
    public async Task<PagedResult<CustomerProfile>> SearchAsync(
        CustomerSearchCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        var whereExpr = BuildPredicate(criteria.Keywords);
        var total = await repo.CountAsync(whereExpr, cancellationToken: cancellationToken);
        if (total == 0)
        {
            return new PagedResult<CustomerProfile> { Items = [], Total = 0 };
        }

        var items = await repo
            .Where(whereExpr)
            .OrderByDescending(x => x.Id)
            .Skip(criteria.Skip)
            .Take(criteria.Take)
            .ToListAsync(cancellationToken);

        return new PagedResult<CustomerProfile> { Items = items, Total = total };
    }

    public async Task<IReadOnlyList<CustomerProfile>> ListOptionsAsync(
        string? keywords,
        int take,
        CancellationToken cancellationToken = default)
    {
        var whereExpr = BuildPredicate(keywords);
        return await repo
            .Where(whereExpr)
            .OrderBy(x => x.Code)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    private static Expression<Func<CustomerProfile, bool>> BuildPredicate(string? keywords)
    {
        if (string.IsNullOrWhiteSpace(keywords))
        {
            return x => !x.IsDeleted;
        }

        var kw = keywords.Trim();
        return ExpressionCreator
            .New<CustomerProfile>()
            .And(x => !x.IsDeleted)
            .And(x => EF.Functions.Like(x.Code, $"%{kw}%")
                      || EF.Functions.Like(x.Name, $"%{kw}%")
                      || EF.Functions.Like(x.Mobile, $"%{kw}%"));
    }
}
