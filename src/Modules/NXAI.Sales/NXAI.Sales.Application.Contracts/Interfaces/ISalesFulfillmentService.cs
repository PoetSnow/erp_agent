using NXAI.Infra.Repository.Interceptor;
using NXAI.Sales.Application.Contracts.Dtos;

namespace NXAI.Sales.Application.Contracts.Interfaces;

public interface ISalesFulfillmentService : IAppService
{
    /// <summary>Get For Fulfillment。</summary>
    Task<SalesOrderFulfillmentDto?> GetForFulfillmentAsync(long salesOrderId);

    [UnitOfWork]
    /// <summary>Record Shipment。</summary>
    Task RecordShipmentAsync(long salesOrderLineId, decimal qty);
}
