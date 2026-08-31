using NXAI.SupplyChain.Domain.Aggregates;
using NXAI.SupplyChain.Domain.Repositories;

namespace NXAI.SupplyChain.Infrastructure.Repositories;

internal sealed class PurchaseOrderRepository(IEfBasicRepository<PurchaseOrder> repo) : IPurchaseOrderRepository
{
    /// <inheritdoc />
    public Task<PurchaseOrder?> GetForWriteWithLinesAsync(long id, CancellationToken cancellationToken = default) =>
        repo.GetAsync(id, navigationPropertyPath: x => x.Lines, writeDb: true, cancellationToken: cancellationToken);

    /// <inheritdoc />
    public Task<PurchaseOrder?> GetWithLinesAsync(long id, CancellationToken cancellationToken = default) =>
        repo.GetAsync(id, navigationPropertyPath: x => x.Lines, cancellationToken: cancellationToken);

    /// <inheritdoc />
    public Task<PurchaseOrder?> FindByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken = default) =>
        repo.Where(x => x.IdempotencyKey == idempotencyKey).FirstOrDefaultAsync(cancellationToken);

    /// <inheritdoc />
    public Task InsertAsync(PurchaseOrder order, CancellationToken cancellationToken = default) =>
        repo.InsertAsync(order, cancellationToken);

    /// <inheritdoc />
    public Task UpdateAsync(PurchaseOrder order, CancellationToken cancellationToken = default) =>
        repo.UpdateAsync(order, cancellationToken);
}
