using NXAI.Sales.Domain.Ports;
using NXAI.SupplyChain.Application.Contracts.Interfaces;

namespace NXAI.Sales.Infrastructure.Readers;

internal sealed class OutboundBlockReader(ISalesOutboundQueryService salesOutboundQueryService) : IOutboundBlockReader
{
    /// <inheritdoc />
    public Task<bool> HasActiveOutboundAsync(long salesOrderId, CancellationToken cancellationToken = default) =>
        salesOutboundQueryService.HasActiveOutboundForSalesOrderAsync(salesOrderId);
}
