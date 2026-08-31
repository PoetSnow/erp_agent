using NXAI.Sales.Application.Contracts.Dtos;
using NXAI.Sales.Application.Contracts.Interfaces;
using NXAI.Sales.Domain.Models;
using NXAI.Sales.Domain.Queries;

namespace NXAI.Sales.Infrastructure.Queries;

/// <summary>
/// 履约读模型 → Contracts DTO 适配（跨模块防腐边界）。
/// </summary>
internal sealed class SalesFulfillmentQueryAppService(ISalesFulfillmentQuery fulfillmentQuery)
    : ISalesFulfillmentQueryService
{
    /// <inheritdoc />
    public async Task<SalesOrderFulfillmentDto?> GetForFulfillmentAsync(
        long salesOrderId,
        CancellationToken cancellationToken = default)
    {
        var readModel = await fulfillmentQuery.GetAsync(salesOrderId, cancellationToken);
        return readModel is null ? null : Map(readModel);
    }

    private static SalesOrderFulfillmentDto Map(SalesOrderFulfillmentReadModel model) => new()
    {
        Id = model.Id,
        OrderNo = model.OrderNo,
        ServiceRegionId = model.ServiceRegionId,
        CustomerId = model.CustomerId,
        Status = model.Status,
        ChannelType = model.ChannelType,
        ChannelSource = model.ChannelSource,
        ExternalOrderNo = model.ExternalOrderNo,
        DeliveryMode = model.DeliveryMode,
        ConsigneeName = model.ConsigneeName,
        ConsigneeMobile = model.ConsigneeMobile,
        ConsigneeRegionCode = model.ConsigneeRegionCode,
        ConsigneeAddress = model.ConsigneeAddress,
        Kits = model.Kits.Select(x => new SalesOrderFulfillmentKitDto
        {
            Id = x.Id,
            KitLineNo = x.KitLineNo,
            SalesKitBomCode = x.SalesKitBomCode,
            SalesKitBomName = x.SalesKitBomName,
            KitQty = x.KitQty,
        }).ToList(),
        Lines = model.Lines.Select(x => new SalesOrderFulfillmentLineDto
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
