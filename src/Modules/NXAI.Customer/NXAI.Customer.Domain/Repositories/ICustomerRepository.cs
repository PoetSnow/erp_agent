using NXAI.Customer.Domain.Aggregates;

namespace NXAI.Customer.Domain.Repositories;

public interface ICustomerRepository
{
    Task<CustomerProfile?> GetAsync(long id, CancellationToken cancellationToken = default);
    Task<CustomerProfile?> GetForWriteAsync(long id, CancellationToken cancellationToken = default);
    Task<bool> ExistsByCodeAsync(string code, long? excludeId, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(long id, CancellationToken cancellationToken = default);
    Task InsertAsync(CustomerProfile entity, CancellationToken cancellationToken = default);
    Task UpdateAsync(CustomerProfile entity, CancellationToken cancellationToken = default);
    Task DeleteAsync(long[] ids, CancellationToken cancellationToken = default);
}
