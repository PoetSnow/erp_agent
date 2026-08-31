using NXAI.Customer.Application.Contracts.Interfaces;
using NXAI.Customer.Domain.Repositories;

namespace NXAI.Customer.Infrastructure.Readers;

internal sealed class CustomerReader(ICustomerRepository repo) : ICustomerReader
{
    public Task<bool> ExistsAsync(long customerId, CancellationToken cancellationToken = default) =>
        repo.ExistsAsync(customerId, cancellationToken);
}
