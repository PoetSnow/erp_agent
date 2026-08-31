using NXAI.SupplyChain.Domain.Aggregates;
using NXAI.SupplyChain.Domain.Ports;
using NXAI.SupplyChain.Domain.ValueObjects;

namespace NXAI.SupplyChain.Infrastructure.Allocators;

internal sealed class PurchaseReturnNumberAllocator(IEfBasicRepository<PurchaseReturn> purchaseReturnRepo)
    : IPurchaseReturnNumberAllocator
{
    /// <inheritdoc />
    public async Task<PurchaseReturnNumber> AllocateAsync(DateTime returnDate, CancellationToken cancellationToken = default)
    {
        var prefix = PurchaseReturnNumber.BuildDatePrefix(returnDate);
        var todayCount = await purchaseReturnRepo.CountAsync(
            x => EF.Functions.Like(x.ReturnNo, $"{prefix}%"),
            cancellationToken: cancellationToken);

        return PurchaseReturnNumber.Create(returnDate, todayCount + 1);
    }
}
