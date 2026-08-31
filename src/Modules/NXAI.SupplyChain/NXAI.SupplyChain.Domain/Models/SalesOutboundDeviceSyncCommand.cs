namespace NXAI.SupplyChain.Domain.Models;

public sealed class SalesOutboundDeviceSyncCommand
{
    public long StockOutboundId { get; init; }

    public long? ServiceRegionId { get; init; }

    public long? CustomerId { get; init; }

    public IReadOnlyList<string> ProductSerialNos { get; init; } = [];
}
