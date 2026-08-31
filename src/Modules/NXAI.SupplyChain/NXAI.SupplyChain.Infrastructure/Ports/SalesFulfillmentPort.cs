using NXAI.Sales.Application.Contracts.Exceptions;
using NXAI.Sales.Application.Contracts.Interfaces;
using NXAI.SupplyChain.Domain.Exceptions;
using NXAI.SupplyChain.Domain.Ports;

namespace NXAI.SupplyChain.Infrastructure.Ports;

internal sealed class SalesFulfillmentPort(ISalesFulfillmentService salesFulfillmentService) : ISalesFulfillmentPort
{
    /// <inheritdoc />
    public async Task RecordShipmentAsync(long salesOrderLineId, decimal qty, CancellationToken cancellationToken = default)
    {
        try
        {
            await salesFulfillmentService.RecordShipmentAsync(salesOrderLineId, qty);
        }
        catch (SalesFulfillmentNotFoundException ex)
        {
            throw new StockOutboundDomainException(ex.Message);
        }
        catch (SalesFulfillmentException ex)
        {
            throw new StockOutboundDomainException(ex.Message);
        }
    }
}
