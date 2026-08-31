using NXAI.Customer.Domain.Aggregates;
using NXAI.Customer.Domain.Repositories;

namespace NXAI.Customer.Infrastructure.Repositories;

internal sealed class RegulationOutputChannelRepository(
    IEfBasicRepository<RegulationOutputChannel> repo,
    IEfRepository<RegulationOutputChannel> efRepo) : IRegulationOutputChannelRepository
{
    public Task<RegulationOutputChannel?> GetAsync(long id, CancellationToken cancellationToken = default) =>
        repo.GetAsync(id, cancellationToken: cancellationToken);

    public Task<RegulationOutputChannel?> GetForWriteAsync(long id, CancellationToken cancellationToken = default) =>
        repo.GetAsync(id, writeDb: true, cancellationToken: cancellationToken);

    public Task<bool> ExistsByCodeAsync(string code, long? customerId, long? excludeId, CancellationToken cancellationToken = default) =>
        repo.AnyAsync(
            x => x.Code == code && x.CustomerId == customerId && (!excludeId.HasValue || x.Id != excludeId),
            cancellationToken: cancellationToken);

    public Task<bool> ExistsByItemTypeAsync(int itemType, long? customerId, long? excludeId, CancellationToken cancellationToken = default) =>
        repo.AnyAsync(
            x => x.ItemType == itemType && x.CustomerId == customerId && (!excludeId.HasValue || x.Id != excludeId),
            cancellationToken: cancellationToken);

    public async Task<List<RegulationOutputChannel>> ListEnabledForCustomerAsync(long? customerId, CancellationToken cancellationToken = default)
    {
        if (customerId.HasValue)
        {
            var customerRows = await repo
                .Where(x => x.CustomerId == customerId && x.Status && !x.IsDeleted)
                .OrderBy(x => x.SortNo)
                .ThenByDescending(x => x.Id)
                .ToListAsync(cancellationToken);
            if (customerRows.Count > 0)
            {
                return customerRows;
            }
        }

        return await repo
            .Where(x => x.CustomerId == null && x.Status && !x.IsDeleted)
            .OrderBy(x => x.SortNo)
            .ThenByDescending(x => x.Id)
            .ToListAsync(cancellationToken);
    }

    public Task InsertAsync(RegulationOutputChannel entity, CancellationToken cancellationToken = default) =>
        repo.InsertAsync(entity, cancellationToken);

    public Task UpdateAsync(RegulationOutputChannel entity, CancellationToken cancellationToken = default) =>
        repo.UpdateAsync(entity, cancellationToken);

    public Task DeleteAsync(long[] ids, CancellationToken cancellationToken = default) =>
        efRepo.ExecuteDeleteAsync(x => ids.Contains(x.Id), cancellationToken);
}
