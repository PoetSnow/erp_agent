using NXAI.Sales.Domain.Aggregates;
using NXAI.Sales.Domain.Models;
using NXAI.Sales.Domain.Ports;
using NXAI.Sales.Domain.Queries;

namespace NXAI.Sales.Infrastructure.Queries;

/// <summary>
/// 销售单履约读模型查询实现：EF 加载 + ProductReader 补充序列号管理标记。
/// </summary>
internal sealed class SalesFulfillmentQuery(
    IEfBasicRepository<SalesOrder> salesOrderRepo,
    IProductReader productReader) : ISalesFulfillmentQuery
{
    /// <inheritdoc />
    public async Task<SalesOrderFulfillmentReadModel?> GetAsync(
        long salesOrderId,
        CancellationToken cancellationToken = default)
    {
        var entity = await salesOrderRepo.GetAsync(
            salesOrderId,
            navigationPropertyPaths: [x => x.Lines, x => x.Kits],
            cancellationToken: cancellationToken);

        if (entity is null || entity.IsDeleted)
        {
            return null;
        }

        var kits = entity.Kits
            .Where(x => !x.IsDeleted)
            .OrderBy(x => x.KitLineNo)
            .ToList();

        var kitMap = kits.ToDictionary(x => x.Id);
        var activeLines = entity.Lines
            .Where(x => !x.IsDeleted)
            .OrderBy(x => x.LineNo)
            .ToList();

        var productIds = activeLines.Select(x => x.ProductId).Distinct().ToList();
        var productLabels = productIds.Count == 0
            ? new Dictionary<long, ProductRef>()
            : await productReader.GetManyAsync(productIds, cancellationToken);

        return new SalesOrderFulfillmentReadModel
        {
            Id = entity.Id,
            OrderNo = entity.OrderNo,
            ServiceRegionId = entity.ServiceRegionId,
            CustomerId = entity.CustomerId,
            Status = entity.Status,
            ChannelType = entity.ChannelType,
            ChannelSource = entity.ChannelSource,
            ExternalOrderNo = entity.ExternalOrderNo,
            DeliveryMode = entity.DeliveryMode,
            ConsigneeName = entity.ConsigneeName,
            ConsigneeMobile = entity.ConsigneeMobile,
            ConsigneeRegionCode = entity.ConsigneeRegionCode,
            ConsigneeAddress = entity.ConsigneeAddress,
            Kits = kits.Select(x => new SalesOrderFulfillmentKitReadModel
            {
                Id = x.Id,
                KitLineNo = x.KitLineNo,
                SalesKitBomCode = x.SalesKitBomCode,
                SalesKitBomName = x.SalesKitBomName,
                KitQty = x.KitQty,
            }).ToList(),
            Lines = activeLines.Select(x =>
            {
                kitMap.TryGetValue(x.SalesOrderKitId ?? 0, out var kit);
                return new SalesOrderFulfillmentLineReadModel
                {
                    Id = x.Id,
                    SalesOrderKitId = x.SalesOrderKitId,
                    SalesKitBomCode = kit?.SalesKitBomCode ?? string.Empty,
                    SalesKitBomName = kit?.SalesKitBomName ?? string.Empty,
                    KitQty = kit?.KitQty ?? 0,
                    ProductId = x.ProductId,
                    ProductCode = x.ProductCode,
                    ProductName = x.ProductName,
                    Qty = x.Qty,
                    ShippedQty = x.ShippedQty,
                    UomId = x.UomId,
                    UomSymbol = x.UomSymbol,
                    IsSerialManaged = productLabels.GetValueOrDefault(x.ProductId)?.IsSerialManaged == true,
                };
            }).ToList(),
        };
    }
}
