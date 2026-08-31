using NXAI.SupplyChain.Domain.Aggregates;
using NXAI.SupplyChain.Domain.Ports;
using NXAI.SupplyChain.Domain.ValueObjects;

namespace NXAI.SupplyChain.Infrastructure.Allocators;

internal sealed class StockInboundNumberAllocator(IEfBasicRepository<StockInbound> stockInboundRepo)
    : IStockInboundNumberAllocator
{
    /// <inheritdoc />
    public async Task<StockInboundNumber> AllocateAsync(DateTime inboundDate, CancellationToken cancellationToken = default)
    {
        var prefix = StockInboundNumber.BuildDatePrefix(inboundDate);
        var todayCount = await stockInboundRepo.CountAsync(
            x => EF.Functions.Like(x.InboundNo, $"{prefix}%"),
            cancellationToken: cancellationToken);

        return StockInboundNumber.Create(inboundDate, todayCount + 1);
    }
}
