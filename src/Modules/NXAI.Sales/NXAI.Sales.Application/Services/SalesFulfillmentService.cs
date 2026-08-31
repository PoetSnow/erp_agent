using NXAI.Sales.Application.Contracts.Exceptions;
using NXAI.Sales.Application.Contracts.Interfaces;
using NXAI.Sales.Domain.Exceptions;
using NXAI.Sales.Domain.Repositories;

namespace NXAI.Sales.Application.Services;

/// <summary>
/// 销售履约应用服务：读走 QueryService，写走 Aggregate + Repository。
/// </summary>
public sealed class SalesFulfillmentService(
    ISalesOrderRepository salesOrderRepository,
    ISalesFulfillmentQueryService fulfillmentQueryService) : AbstractAppService, ISalesFulfillmentService
{
    /// <inheritdoc />
    public Task<SalesOrderFulfillmentDto?> GetForFulfillmentAsync(long salesOrderId) =>
        fulfillmentQueryService.GetForFulfillmentAsync(salesOrderId);

    /// <inheritdoc />
    public async Task RecordShipmentAsync(long salesOrderLineId, decimal qty)
    {
        try
        {
            var order = await salesOrderRepository.GetForWriteByLineIdAsync(salesOrderLineId)
                ?? throw new SalesOrderNotFoundException();

            order.RecordShipment(salesOrderLineId, qty);
            await salesOrderRepository.UpdateAsync(order);
        }
        catch (SalesOrderNotFoundException)
        {
            throw new SalesFulfillmentNotFoundException();
        }
        catch (SalesOrderDomainException ex)
        {
            throw new SalesFulfillmentException(ex.Message);
        }
    }
}
