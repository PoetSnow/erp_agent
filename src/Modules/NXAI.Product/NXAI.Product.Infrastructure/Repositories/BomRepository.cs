using NXAI.Product.Domain.Aggregates;
using NXAI.Product.Domain.Repositories;

namespace NXAI.Product.Infrastructure.Repositories;

internal sealed class BomRepository(
    IEfBasicRepository<Bom> repo,
    IEfRepository<Bom> efRepo) : IBomRepository
{
    /// <inheritdoc />
    public Task<Bom?> GetAsync(long id, CancellationToken cancellationToken = default) =>
        repo.GetAsync(id, cancellationToken: cancellationToken);

    /// <inheritdoc />
    public Task<Bom?> GetForWriteAsync(long id, CancellationToken cancellationToken = default) =>
        repo.GetAsync(id, writeDb: true, cancellationToken: cancellationToken);

    /// <inheritdoc />
    public Task<bool> ExistsByCodeAsync(string code, long? excludeId, CancellationToken cancellationToken = default) =>
        excludeId.HasValue
            ? repo.AnyAsync(x => x.Code == code && x.Id != excludeId, cancellationToken: cancellationToken)
            : repo.AnyAsync(x => x.Code == code, cancellationToken: cancellationToken);

    /// <inheritdoc />
    public Task InsertAsync(Bom entity, CancellationToken cancellationToken = default) =>
        repo.InsertAsync(entity, cancellationToken);

    /// <inheritdoc />
    public Task UpdateAsync(Bom entity, CancellationToken cancellationToken = default) =>
        repo.UpdateAsync(entity, cancellationToken);

    /// <inheritdoc />
    public Task DeleteAsync(long[] ids, CancellationToken cancellationToken = default) =>
        efRepo.ExecuteDeleteAsync(x => ids.Contains(x.Id), cancellationToken);
}
