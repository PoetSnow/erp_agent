using NXAI.Product.Domain.Aggregates;
using NXAI.Product.Domain.Repositories;

namespace NXAI.Product.Infrastructure.Repositories;

internal sealed class BomLineRepository(
    IEfBasicRepository<BomLine> repo,
    IEfRepository<BomLine> efRepo) : IBomLineRepository
{
    /// <inheritdoc />
    public Task<BomLine?> GetAsync(long id, CancellationToken cancellationToken = default) =>
        repo.GetAsync(id, cancellationToken: cancellationToken);

    /// <inheritdoc />
    public Task<BomLine?> GetForWriteAsync(long id, CancellationToken cancellationToken = default) =>
        repo.GetAsync(id, writeDb: true, cancellationToken: cancellationToken);

    /// <inheritdoc />
    public Task InsertAsync(BomLine entity, CancellationToken cancellationToken = default) =>
        repo.InsertAsync(entity, cancellationToken);

    /// <inheritdoc />
    public Task UpdateAsync(BomLine entity, CancellationToken cancellationToken = default) =>
        repo.UpdateAsync(entity, cancellationToken);

    /// <inheritdoc />
    public Task DeleteAsync(long[] ids, CancellationToken cancellationToken = default) =>
        efRepo.ExecuteDeleteAsync(x => ids.Contains(x.Id), cancellationToken);
}
