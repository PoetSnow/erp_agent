using NXAI.Sales.Application.Contracts.Interfaces;
using NXAI.SupplyChain.Domain.Models;
using NXAI.SupplyChain.Domain.Ports;

namespace NXAI.SupplyChain.Infrastructure.Readers;

internal sealed class SalesFulfillmentReader(ISalesFulfillmentService salesFulfillmentService) : ISalesFulfillmentReader
{
    /// <inheritdoc />
    public async Task<FulfillmentSalesOrderSnapshot?> GetForFulfillmentAsync(
        long salesOrderId,
        CancellationToken cancellationToken = default)
    {
        var dto = await salesFulfillmentService.GetForFulfillmentAsync(salesOrderId);
        if (dto is null)
        {
            return null;
        }

        return new FulfillmentSalesOrderSnapshot
        {
            Id = dto.Id,
            OrderNo = dto.OrderNo,
            ServiceRegionId = dto.ServiceRegionId > 0 ? dto.ServiceRegionId : null,
            CustomerId = dto.CustomerId,
            Status = dto.Status,
            ChannelType = dto.ChannelType,
            ChannelSource = dto.ChannelSource,
            ExternalOrderNo = dto.ExternalOrderNo,
            DeliveryMode = dto.DeliveryMode,
            ConsigneeName = dto.ConsigneeName,
            ConsigneeMobile = dto.ConsigneeMobile,
            ConsigneeRegionCode = dto.ConsigneeRegionCode,
            ConsigneeAddress = dto.ConsigneeAddress,
            Lines = dto.Lines.Select(x => new FulfillmentSalesOrderLineSnapshot
            {
                Id = x.Id,
                SalesOrderKitId = x.SalesOrderKitId,
                SalesKitBomCode = x.SalesKitBomCode,
                SalesKitBomName = x.SalesKitBomName,
                KitQty = x.KitQty,
                ProductId = x.ProductId,
                ProductCode = x.ProductCode,
                ProductName = x.ProductName,
                Qty = x.Qty,
                ShippedQty = x.ShippedQty,
                UomId = x.UomId,
                UomSymbol = x.UomSymbol,
                IsSerialManaged = x.IsSerialManaged,
            }).ToList(),
        };
    }
}
