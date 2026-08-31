using NXAI.Customer.Domain.Aggregates;

namespace NXAI.Customer.Domain.Queries;

public sealed class CustomerSearchCriteria : PagedQueryCriteria
{
    public string? Keywords { get; init; }
}

public interface ICustomerQuery
{
    Task<PagedResult<CustomerProfile>> SearchAsync(CustomerSearchCriteria criteria, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CustomerProfile>> ListOptionsAsync(string? keywords, int take, CancellationToken cancellationToken = default);
}
