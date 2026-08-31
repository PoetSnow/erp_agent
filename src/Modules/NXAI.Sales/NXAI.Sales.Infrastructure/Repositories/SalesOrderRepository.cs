using NXAI.Sales.Domain.Aggregates;
using NXAI.Sales.Domain.Repositories;

namespace NXAI.Sales.Infrastructure.Repositories;

internal sealed class SalesOrderRepository(IEfBasicRepository<SalesOrder> repo) : ISalesOrderRepository
{
    /// <inheritdoc />
    public Task<SalesOrder?> GetForWriteWithLinesAndKitsAsync(long id, CancellationToken cancellationToken = default) =>
        repo.GetAsync(
            id,
            navigationPropertyPaths: [x => x.Lines, x => x.Kits],
            writeDb: true,
            cancellationToken: cancellationToken);

    /// <inheritdoc />
    public Task<SalesOrder?> GetWithLinesAndKitsAsync(long id, CancellationToken cancellationToken = default) =>
        repo.GetAsync(
            id,
            navigationPropertyPaths: [x => x.Lines, x => x.Kits],
            cancellationToken: cancellationToken);

    /// <inheritdoc />
    public Task<SalesOrder?> GetForWriteWithLinesAsync(long id, CancellationToken cancellationToken = default) =>
        repo.GetAsync(id, navigationPropertyPath: x => x.Lines, writeDb: true, cancellationToken: cancellationToken);

    /// <inheritdoc />
    public Task<SalesOrder?> GetForWriteByLineIdAsync(long salesOrderLineId, CancellationToken cancellationToken = default) =>
        repo.Where(x => x.Lines.Any(l => l.Id == salesOrderLineId), writeDb: true, noTracking: false)
            .Include(x => x.Lines)
            .FirstOrDefaultAsync(cancellationToken);

    /// <inheritdoc />
    public Task<SalesOrder?> FindByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken = default) =>
        repo.Where(x => x.IdempotencyKey == idempotencyKey).FirstOrDefaultAsync(cancellationToken);

    /// <inheritdoc />
    public Task InsertAsync(SalesOrder order, CancellationToken cancellationToken = default) =>
        repo.InsertAsync(order, cancellationToken);

    /// <inheritdoc />
    public Task UpdateAsync(SalesOrder order, CancellationToken cancellationToken = default) =>
        repo.UpdateAsync(order, cancellationToken);
}
