using NXAI.SupplyChain.Domain.Aggregates;
using NXAI.SupplyChain.Domain.Ports;
using NXAI.SupplyChain.Domain.ValueObjects;

namespace NXAI.SupplyChain.Infrastructure.Allocators;

internal sealed class StockOutboundNumberAllocator(IEfBasicRepository<StockOutbound> stockOutboundRepo)
    : IStockOutboundNumberAllocator
{
    /// <inheritdoc />
    public async Task<StockOutboundNumber> AllocateAsync(DateTime outboundDate, CancellationToken cancellationToken = default)
    {
        var prefix = StockOutboundNumber.BuildDatePrefix(outboundDate);
        var todayCount = await stockOutboundRepo.CountAsync(
            x => EF.Functions.Like(x.OutboundNo, $"{prefix}%"),
            cancellationToken: cancellationToken);

        return StockOutboundNumber.Create(outboundDate, todayCount + 1);
    }
}
