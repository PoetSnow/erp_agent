using NXAI.SupplyChain.Domain.Aggregates;
using NXAI.SupplyChain.Domain.Ports;
using NXAI.SupplyChain.Domain.ValueObjects;

namespace NXAI.SupplyChain.Infrastructure.Allocators;

internal sealed class PurchaseOrderNumberAllocator(IEfBasicRepository<PurchaseOrder> purchaseOrderRepo)
    : IPurchaseOrderNumberAllocator
{
    /// <inheritdoc />
    public async Task<int> AllocateDailySequenceAsync(DateTime orderDate, CancellationToken cancellationToken = default)
    {
        var prefix = PurchaseOrderNumber.BuildDatePrefix(orderDate);
        var todayCount = await purchaseOrderRepo.CountAsync(
            x => EF.Functions.Like(x.OrderNo, $"{prefix}%"),
            cancellationToken: cancellationToken);

        return todayCount + 1;
    }

    /// <inheritdoc />
    public async Task<PurchaseOrderNumber> AllocateAsync(DateTime orderDate, CancellationToken cancellationToken = default)
    {
        var sequence = await AllocateDailySequenceAsync(orderDate, cancellationToken);
        return PurchaseOrderNumber.Create(orderDate, sequence);
    }
}
