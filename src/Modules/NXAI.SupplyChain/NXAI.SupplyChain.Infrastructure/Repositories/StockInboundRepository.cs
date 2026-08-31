using NXAI.SupplyChain.Domain.Aggregates;
using NXAI.SupplyChain.Domain.Entities;
using NXAI.SupplyChain.Domain.Repositories;

namespace NXAI.SupplyChain.Infrastructure.Repositories;

internal sealed class StockInboundRepository(
    IEfBasicRepository<StockInbound> inboundRepo,
    IEfBasicRepository<StockInboundSerial> serialRepo) : IStockInboundRepository
{
    /// <inheritdoc />
    public Task<StockInbound?> GetForWriteWithLinesAsync(long id, CancellationToken cancellationToken = default) =>
        inboundRepo.GetAsync(id, navigationPropertyPath: x => x.Lines, writeDb: true, cancellationToken: cancellationToken);

    /// <inheritdoc />
    public Task<StockInbound?> GetWithLinesAsync(long id, CancellationToken cancellationToken = default) =>
        inboundRepo.GetAsync(id, navigationPropertyPath: x => x.Lines, cancellationToken: cancellationToken);

    /// <inheritdoc />
    public Task InsertAsync(StockInbound inbound, CancellationToken cancellationToken = default) =>
        inboundRepo.InsertAsync(inbound, cancellationToken);

    /// <inheritdoc />
    public async Task InsertSerialsAsync(IReadOnlyList<StockInboundSerial> serials, CancellationToken cancellationToken = default)
    {
        foreach (var serial in serials)
        {
            await serialRepo.InsertAsync(serial, cancellationToken);
        }
    }

    /// <inheritdoc />
    public Task UpdateAsync(StockInbound inbound, CancellationToken cancellationToken = default) =>
        inboundRepo.UpdateAsync(inbound, cancellationToken);

    /// <inheritdoc />
    public async Task<IReadOnlyList<StockInboundSerial>> GetSerialsByInboundIdAsync(
        long stockInboundId,
        CancellationToken cancellationToken = default) =>
        await serialRepo.Where(x => x.StockInboundId == stockInboundId).ToListAsync(cancellationToken);
}
