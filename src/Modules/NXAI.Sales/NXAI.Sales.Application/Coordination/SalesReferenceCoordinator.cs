using NXAI.Customer.Application.Contracts.Interfaces;
using NXAI.Sales.Domain.Exceptions;
using NXAI.Sales.Domain.Models;
using NXAI.Sales.Domain.Ports;
using NXAI.Sales.Domain.Rules;

namespace NXAI.Sales.Application.Coordination;

public sealed class SalesReferenceCoordinator(
    IServiceRegionReader serviceRegionReader,
    IProductReader productReader,
    IUnitReader unitReader,
    ISalesKitBomReader salesKitBomReader,
    IOutboundBlockReader outboundBlockReader,
    ICustomerReader customerReader)
{
    public async Task ValidateDraftHeaderAsync(
        long serviceRegionId,
        long? customerId = null,
        CancellationToken cancellationToken = default)
    {
        var region = await serviceRegionReader.GetAsync(serviceRegionId, cancellationToken)
            ?? throw new SalesOrderDomainException("服务区域不存在");
        SalesReferenceRules.ValidateServiceRegion(region);

        if (customerId is > 0 && !await customerReader.ExistsAsync(customerId.Value, cancellationToken))
        {
            throw new SalesOrderDomainException("商业客户不存在");
        }
    }

    public async Task EnsureNoActiveOutboundAsync(long salesOrderId, CancellationToken cancellationToken = default)
    {
        var hasActive = await outboundBlockReader.HasActiveOutboundAsync(salesOrderId, cancellationToken);
        SalesOutboundBlockRules.EnsureNoActiveOutbound(hasActive);
    }

    public async Task<IReadOnlyList<ResolvedSalesKitContext>> ResolveKitsAsync(
        IReadOnlyList<SalesOrderKitCommand> kitCommands,
        CancellationToken cancellationToken = default)
    {
        var resolved = new List<ResolvedSalesKitContext>();
        foreach (var kitCommand in kitCommands)
        {
            var bom = await salesKitBomReader.GetHeaderAsync(kitCommand.SalesKitBomId, cancellationToken)
                ?? throw new SalesOrderDomainException("销售套装不存在");
            var header = SalesReferenceRules.ValidateSalesKitHeader(bom);
            var bomLines = await salesKitBomReader.GetLinesAsync(kitCommand.SalesKitBomId, cancellationToken);
            if (bomLines.Count == 0)
            {
                throw new SalesOrderDomainException($"销售套装[{header.Code}]无可用成品明细");
            }

            var lineContexts = new List<ResolvedSalesKitLineContext>();
            foreach (var bomLine in bomLines)
            {
                var product = await productReader.GetAsync(bomLine.ProductId, cancellationToken)
                    ?? throw new SalesOrderDomainException("产品不存在");
                var unit = await unitReader.GetAsync(bomLine.UomId, cancellationToken)
                    ?? throw new SalesOrderDomainException("计量单位不存在");
                SalesReferenceRules.ValidateProductFulfillable(product, unit);
                lineContexts.Add(new ResolvedSalesKitLineContext
                {
                    BomLineId = bomLine.BomLineId,
                    ProductId = bomLine.ProductId,
                    Qty = bomLine.Qty,
                    UomId = bomLine.UomId,
                    LineSnapshot = SalesReferenceRules.BuildLineSnapshot(product, unit),
                });
            }

            resolved.Add(new ResolvedSalesKitContext
            {
                SalesKitBomId = kitCommand.SalesKitBomId,
                KitQty = kitCommand.KitQty,
                Header = header,
                Lines = lineContexts,
            });
        }

        return resolved;
    }

    public Task<IReadOnlyDictionary<long, ProductRef>> GetProductLabelsAsync(
        IReadOnlyCollection<long> productIds,
        CancellationToken cancellationToken = default) =>
        productReader.GetManyAsync(productIds, cancellationToken);
}
