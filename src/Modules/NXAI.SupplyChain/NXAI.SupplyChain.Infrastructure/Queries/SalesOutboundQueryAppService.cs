using NXAI.SupplyChain.Application.Contracts.Interfaces;
using NXAI.SupplyChain.Domain.Queries;

namespace NXAI.SupplyChain.Infrastructure.Queries;

internal sealed class SalesOutboundQueryAppService(IStockOutboundQuery stockOutboundQuery)
    : AbstractAppService, ISalesOutboundQueryService
{
    /// <inheritdoc />
    public Task<bool> HasActiveOutboundForSalesOrderAsync(long salesOrderId) =>
        stockOutboundQuery.HasActiveOutboundForSalesOrderAsync(salesOrderId);
}
