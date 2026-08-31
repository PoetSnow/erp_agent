using NXAI.Customer.Domain.Aggregates;
using NXAI.Customer.Domain.Repositories;

namespace NXAI.Customer.Infrastructure.Repositories;

internal sealed class CustomerRepository(
    IEfBasicRepository<CustomerProfile> repo,
    IEfRepository<CustomerProfile> efRepo) : ICustomerRepository
{
    public Task<CustomerProfile?> GetAsync(long id, CancellationToken cancellationToken = default) =>
        repo.GetAsync(id, cancellationToken: cancellationToken);

    public Task<CustomerProfile?> GetForWriteAsync(long id, CancellationToken cancellationToken = default) =>
        repo.GetAsync(id, writeDb: true, cancellationToken: cancellationToken);

    public Task<bool> ExistsByCodeAsync(string code, long? excludeId, CancellationToken cancellationToken = default) =>
        excludeId.HasValue
            ? repo.AnyAsync(x => x.Code == code && x.Id != excludeId, cancellationToken: cancellationToken)
            : repo.AnyAsync(x => x.Code == code, cancellationToken: cancellationToken);

    public Task<bool> ExistsAsync(long id, CancellationToken cancellationToken = default) =>
        repo.AnyAsync(x => x.Id == id, cancellationToken: cancellationToken);

    public Task InsertAsync(CustomerProfile entity, CancellationToken cancellationToken = default) =>
        repo.InsertAsync(entity, cancellationToken);

    public Task UpdateAsync(CustomerProfile entity, CancellationToken cancellationToken = default) =>
        repo.UpdateAsync(entity, cancellationToken);

    public Task DeleteAsync(long[] ids, CancellationToken cancellationToken = default) =>
        efRepo.ExecuteDeleteAsync(x => ids.Contains(x.Id), cancellationToken);
}
