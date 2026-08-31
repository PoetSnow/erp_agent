using NXAI.Product.Domain.Repositories;
using ProductEntity = NXAI.Product.Domain.Aggregates.Product;

namespace NXAI.Product.Infrastructure.Repositories;

internal sealed class ProductRepository(
    IEfBasicRepository<ProductEntity> repo,
    IEfRepository<ProductEntity> efRepo) : IProductRepository
{
    /// <inheritdoc />
    public Task<ProductEntity?> GetAsync(long id, CancellationToken cancellationToken = default) =>
        repo.GetAsync(id, cancellationToken: cancellationToken);

    /// <inheritdoc />
    public Task<ProductEntity?> GetForWriteAsync(long id, CancellationToken cancellationToken = default) =>
        repo.GetAsync(id, writeDb: true, cancellationToken: cancellationToken);

    /// <inheritdoc />
    public async Task<IReadOnlyList<ProductEntity>> GetByIdsAsync(IReadOnlyList<long> ids, CancellationToken cancellationToken = default)
    {
        if (ids.Count == 0)
        {
            return [];
        }

        return await repo
            .Where(x => ids.Contains(x.Id))
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public Task<bool> ExistsByCodeAsync(string code, long? excludeId, CancellationToken cancellationToken = default) =>
        excludeId.HasValue
            ? repo.AnyAsync(x => x.Code == code && x.Id != excludeId, cancellationToken: cancellationToken)
            : repo.AnyAsync(x => x.Code == code, cancellationToken: cancellationToken);

    /// <inheritdoc />
    public Task InsertAsync(ProductEntity entity, CancellationToken cancellationToken = default) =>
        repo.InsertAsync(entity, cancellationToken);

    /// <inheritdoc />
    public Task UpdateAsync(ProductEntity entity, CancellationToken cancellationToken = default) =>
        repo.UpdateAsync(entity, cancellationToken);

    /// <inheritdoc />
    public Task DeleteAsync(long[] ids, CancellationToken cancellationToken = default) =>
        efRepo.ExecuteDeleteAsync(x => ids.Contains(x.Id), cancellationToken);
}
