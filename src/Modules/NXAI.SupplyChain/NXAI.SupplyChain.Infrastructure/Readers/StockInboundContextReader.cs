using NXAI.SupplyChain.Domain.Aggregates;
using NXAI.SupplyChain.Domain.Ports;

namespace NXAI.SupplyChain.Infrastructure.Readers;

internal sealed class StockInboundContextReader(IEfBasicRepository<StockInbound> stockInboundRepo) : IStockInboundContextReader
{
    /// <inheritdoc />
    public async Task<IReadOnlyDictionary<long, decimal>> GetPendingInboundQtyByPoLineAsync(
        long purchaseOrderId,
        long? excludeInboundId = null,
        CancellationToken cancellationToken = default)
    {
        var draftInbounds = await stockInboundRepo
            .Where(x => x.PurchaseOrderId == purchaseOrderId && x.Status == StockInbound.StatusDraft)
            .ToListAsync(cancellationToken);

        var result = new Dictionary<long, decimal>();
        foreach (var draft in draftInbounds)
        {
            if (excludeInboundId.HasValue && draft.Id == excludeInboundId.Value)
            {
                continue;
            }

            var inboundWithLines = draft.Lines.Count > 0
                ? draft
                : await stockInboundRepo.GetAsync(
                    draft.Id,
                    navigationPropertyPath: x => x.Lines,
                    cancellationToken: cancellationToken);

            if (inboundWithLines is null)
            {
                continue;
            }

            foreach (var line in inboundWithLines.Lines)
            {
                if (!line.SourcePurchaseOrderLineId.HasValue)
                {
                    continue;
                }

                var poLineId = line.SourcePurchaseOrderLineId.Value;
                result[poLineId] = result.GetValueOrDefault(poLineId) + line.Qty;
            }
        }

        return result;
    }
}
