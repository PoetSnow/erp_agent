using NXAI.SupplyChain.Domain.Aggregates;
using NXAI.SupplyChain.Domain.Entities;
using NXAI.SupplyChain.Domain.Exceptions;
using NXAI.SupplyChain.Domain.Repositories;

namespace NXAI.SupplyChain.Infrastructure.Repositories;

internal sealed class StockOutboundRepository(
    IEfBasicRepository<StockOutbound> outboundRepo,
    IEfBasicRepository<StockOutboundSerial> serialRepo) : IStockOutboundRepository
{
    /// <inheritdoc />
    public Task<StockOutbound?> GetWithLinesAsync(long id, CancellationToken cancellationToken = default) =>
        outboundRepo.GetAsync(id, navigationPropertyPath: x => x.Lines, cancellationToken: cancellationToken);

    /// <inheritdoc />
    public Task<StockOutbound?> GetForWriteWithLinesAsync(long id, CancellationToken cancellationToken = default) =>
        outboundRepo.GetAsync(id, navigationPropertyPath: x => x.Lines, writeDb: true, cancellationToken: cancellationToken);

    /// <inheritdoc />
    public Task<StockOutbound?> GetForWriteAsync(long id, CancellationToken cancellationToken = default) =>
        outboundRepo.GetAsync(id, writeDb: true, cancellationToken: cancellationToken);

    /// <inheritdoc />
    public Task InsertAsync(StockOutbound outbound, CancellationToken cancellationToken = default) =>
        outboundRepo.InsertAsync(outbound, cancellationToken);

    /// <inheritdoc />
    public Task UpdateAsync(StockOutbound outbound, CancellationToken cancellationToken = default) =>
        outboundRepo.UpdateAsync(outbound, cancellationToken);

    /// <inheritdoc />
    public async Task<IReadOnlyList<StockOutboundSerial>> GetSerialsByOutboundIdAsync(
        long stockOutboundId,
        CancellationToken cancellationToken = default) =>
        await serialRepo.Where(x => x.StockOutboundId == stockOutboundId).ToListAsync(cancellationToken);

    /// <inheritdoc />
    public async Task DeleteSerialsByOutboundIdAsync(long stockOutboundId, CancellationToken cancellationToken = default)
    {
        var serials = await serialRepo
            .Where(x => x.StockOutboundId == stockOutboundId, writeDb: true)
            .ToListAsync(cancellationToken);
        if (serials.Count == 0)
        {
            return;
        }

        await serialRepo.RemoveRangeAsync(serials, cancellationToken);
    }

    /// <inheritdoc />
    public async Task PrepareProductSerialsForSalesOutboundAsync(
        IReadOnlyList<(long ProductId, string SerialNo)> serialKeys,
        CancellationToken cancellationToken = default)
    {
        if (serialKeys.Count == 0)
        {
            return;
        }

        var normalizedKeys = serialKeys
            .Select(x => (x.ProductId, SerialNo: x.SerialNo.Trim()))
            .Distinct()
            .ToList();
        var keySet = normalizedKeys.ToHashSet();
        var productIds = normalizedKeys.Select(x => x.ProductId).Distinct().ToList();
        var serialNos = normalizedKeys.Select(x => x.SerialNo).Distinct(StringComparer.Ordinal).ToList();

        var existingSerials = await serialRepo
            .Where(x => productIds.Contains(x.ProductId) && serialNos.Contains(x.SerialNo))
            .ToListAsync(cancellationToken);
        var matchingSerials = existingSerials
            .Where(x => keySet.Contains((x.ProductId, x.SerialNo.Trim())))
            .ToList();
        if (matchingSerials.Count == 0)
        {
            return;
        }

        var outboundIds = matchingSerials.Select(x => x.StockOutboundId).Distinct().ToList();
        var outbounds = await outboundRepo
            .Where(x => outboundIds.Contains(x.Id))
            .ToListAsync(cancellationToken);
        var outboundMap = outbounds.ToDictionary(x => x.Id);

        var serialsToRemove = new List<StockOutboundSerial>();
        foreach (var serial in matchingSerials)
        {
            if (!outboundMap.TryGetValue(serial.StockOutboundId, out var outbound))
            {
                serialsToRemove.Add(serial);
                continue;
            }

            if (outbound.Status == StockOutbound.StatusVoided)
            {
                serialsToRemove.Add(serial);
                continue;
            }

            throw new StockOutboundDomainException(
                $"序列号 {serial.SerialNo} 已被出库单 {outbound.OutboundNo} 占用");
        }

        if (serialsToRemove.Count > 0)
        {
            await serialRepo.RemoveRangeAsync(serialsToRemove, cancellationToken);
        }
    }
}
