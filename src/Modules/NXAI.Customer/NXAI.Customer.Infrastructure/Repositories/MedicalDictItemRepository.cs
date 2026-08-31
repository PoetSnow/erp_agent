using NXAI.Customer.Domain.Aggregates;
using NXAI.Customer.Domain.Repositories;

namespace NXAI.Customer.Infrastructure.Repositories;

internal sealed class MedicalDictItemRepository(
    IEfBasicRepository<MedicalDictItem> repo,
    IEfRepository<MedicalDictItem> efRepo) : IMedicalDictItemRepository
{
    /// <inheritdoc />
    public Task<MedicalDictItem?> GetAsync(long id, CancellationToken cancellationToken = default) =>
        repo.GetAsync(id, cancellationToken: cancellationToken);

    /// <inheritdoc />
    public Task<MedicalDictItem?> GetForWriteAsync(long id, CancellationToken cancellationToken = default) =>
        repo.GetAsync(id, writeDb: true, cancellationToken: cancellationToken);

    /// <inheritdoc />
    public Task<bool> ExistsByDictValueAsync(string dictCode, string value, long? excludeId, CancellationToken cancellationToken = default) =>
        excludeId.HasValue
            ? repo.AnyAsync(x => x.DictCode == dictCode && x.Value == value && x.Id != excludeId, cancellationToken: cancellationToken)
            : repo.AnyAsync(x => x.DictCode == dictCode && x.Value == value, cancellationToken: cancellationToken);

    /// <inheritdoc />
    public Task InsertAsync(MedicalDictItem entity, CancellationToken cancellationToken = default) =>
        repo.InsertAsync(entity, cancellationToken);

    /// <inheritdoc />
    public Task UpdateAsync(MedicalDictItem entity, CancellationToken cancellationToken = default) =>
        repo.UpdateAsync(entity, cancellationToken);

    /// <inheritdoc />
    public Task DeleteAsync(long[] ids, CancellationToken cancellationToken = default) =>
        efRepo.ExecuteDeleteAsync(x => ids.Contains(x.Id), cancellationToken);
}
