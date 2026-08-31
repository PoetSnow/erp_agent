using NXAI.SupplyChain.Domain.Aggregates;
using NXAI.SupplyChain.Domain.Entities;
using NXAI.SupplyChain.Domain.Repositories;

namespace NXAI.SupplyChain.Infrastructure.Repositories;

internal sealed class PurchaseReturnRepository(
    IEfBasicRepository<PurchaseReturn> returnRepo,
    IEfBasicRepository<PurchaseReturnSerial> serialRepo) : IPurchaseReturnRepository
{
    /// <inheritdoc />
    public Task<PurchaseReturn?> GetForWriteWithLinesAsync(long id, CancellationToken cancellationToken = default) =>
        returnRepo.GetAsync(id, navigationPropertyPath: x => x.Lines, writeDb: true, cancellationToken: cancellationToken);

    /// <inheritdoc />
    public Task<PurchaseReturn?> GetWithLinesAsync(long id, CancellationToken cancellationToken = default) =>
        returnRepo.GetAsync(id, navigationPropertyPath: x => x.Lines, cancellationToken: cancellationToken);

    /// <inheritdoc />
    public Task InsertAsync(PurchaseReturn purchaseReturn, CancellationToken cancellationToken = default) =>
        returnRepo.InsertAsync(purchaseReturn, cancellationToken);

    /// <inheritdoc />
    public Task UpdateAsync(PurchaseReturn purchaseReturn, CancellationToken cancellationToken = default) =>
        returnRepo.UpdateAsync(purchaseReturn, cancellationToken);

    /// <inheritdoc />
    public async Task<IReadOnlyList<PurchaseReturnSerial>> GetSerialsByReturnIdAsync(
        long purchaseReturnId,
        CancellationToken cancellationToken = default) =>
        await serialRepo.Where(x => x.PurchaseReturnId == purchaseReturnId).ToListAsync(cancellationToken);
}
