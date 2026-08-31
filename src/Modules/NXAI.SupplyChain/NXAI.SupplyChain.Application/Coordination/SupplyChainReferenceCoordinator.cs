using NXAI.SupplyChain.Domain.Aggregates;
using NXAI.SupplyChain.Domain.Exceptions;
using NXAI.SupplyChain.Domain.Models;
using NXAI.SupplyChain.Domain.Ports;
using NXAI.SupplyChain.Domain.Rules;

namespace NXAI.SupplyChain.Application.Coordination;

/// <summary>
/// Application 层跨域协调：Reader 加载快照 → Domain Rules 校验 → 组装 Context。
/// </summary>
public sealed class SupplyChainReferenceCoordinator(
    ISupplierReader supplierReader,
    IMaterialReader materialReader,
    IProductReader productReader,
    IWarehouseReader warehouseReader,
    IUnitReader unitReader,
    ISalesFulfillmentReader salesFulfillmentReader)
{
    public async Task ValidateSupplierAsync(long supplierId, CancellationToken cancellationToken = default)
    {
        var supplier = await supplierReader.GetAsync(supplierId, cancellationToken)
            ?? throw new PurchaseOrderDomainException("供应商不存在");
        SupplyChainReferenceRules.ValidateSupplier(supplier);
    }

    public async Task ValidateWarehouseAsync(long warehouseId, CancellationToken cancellationToken = default)
    {
        var warehouse = await warehouseReader.GetAsync(warehouseId, cancellationToken)
            ?? throw new PurchaseOrderDomainException("仓库不存在");
        SupplyChainReferenceRules.ValidateWarehouse(warehouse);
    }

    public async Task ValidatePurchaseOrderLineMaterialAsync(
        long materialId,
        long uomId,
        CancellationToken cancellationToken = default)
    {
        var material = await materialReader.GetAsync(materialId, cancellationToken)
            ?? throw new PurchaseOrderDomainException("物料不存在");
        var unit = await unitReader.GetAsync(uomId, cancellationToken)
            ?? throw new PurchaseOrderDomainException("计量单位不存在");
        SupplyChainReferenceRules.ValidateMaterialForPurchase(material, unit);
    }

    public async Task ValidatePurchaseOrderLineProductAsync(
        long productId,
        long uomId,
        CancellationToken cancellationToken = default)
    {
        var product = await productReader.GetAsync(productId, cancellationToken)
            ?? throw new PurchaseOrderDomainException("产品不存在");
        var unit = await unitReader.GetAsync(uomId, cancellationToken)
            ?? throw new PurchaseOrderDomainException("计量单位不存在");
        SupplyChainReferenceRules.ValidateProductForPurchase(product, unit);
    }

    public async Task ValidateProductStockableAsync(
        long productId,
        long uomId,
        CancellationToken cancellationToken = default)
    {
        var product = await productReader.GetAsync(productId, cancellationToken)
            ?? throw new PurchaseOrderDomainException("产品不存在");
        var unit = await unitReader.GetAsync(uomId, cancellationToken)
            ?? throw new PurchaseOrderDomainException("计量单位不存在");
        SupplyChainReferenceRules.ValidateProductStockable(product, unit);
    }

    public async Task ValidateProductionInboundAsync(
        long warehouseId,
        long productId,
        long uomId,
        CancellationToken cancellationToken = default)
    {
        await ValidateWarehouseAsync(warehouseId, cancellationToken);
        var product = await productReader.GetAsync(productId, cancellationToken)
            ?? throw new PurchaseOrderDomainException("产品不存在");
        var unit = await unitReader.GetAsync(uomId, cancellationToken)
            ?? throw new PurchaseOrderDomainException("计量单位不存在");
        SupplyChainReferenceRules.ValidateProductProductionInbound(product, unit);
    }

    public async Task ValidatePurchaseOrderCreateAsync(
        PurchaseOrderCreationCommand command,
        CancellationToken cancellationToken = default)
    {
        await ValidateSupplierAsync(command.SupplierId, cancellationToken);
        foreach (var line in command.Lines)
        {
            if (line.LineType == PurchaseOrderLine.LineTypeMaterial)
            {
                await ValidatePurchaseOrderLineMaterialAsync(line.MaterialId!.Value, line.UomId, cancellationToken);
            }
            else
            {
                await ValidatePurchaseOrderLineProductAsync(line.ProductId!.Value, line.UomId, cancellationToken);
            }
        }
    }

    public Task<IReadOnlyDictionary<long, MaterialRef>> GetMaterialLabelsAsync(
        IReadOnlyCollection<long> materialIds,
        CancellationToken cancellationToken = default) =>
        materialReader.GetManyAsync(materialIds, cancellationToken);

    public Task<IReadOnlyDictionary<long, ProductRef>> GetProductLabelsAsync(
        IReadOnlyCollection<long> productIds,
        CancellationToken cancellationToken = default) =>
        productReader.GetManyAsync(productIds, cancellationToken);

    public async Task<FulfillmentSalesOrderSnapshot> GetSalesOrderForOutboundRequiredAsync(
        long salesOrderId,
        CancellationToken cancellationToken = default)
    {
        var salesOrder = await salesFulfillmentReader.GetForFulfillmentAsync(salesOrderId, cancellationToken)
            ?? throw new StockOutboundDomainException("销售订单不存在");
        SupplyChainReferenceRules.ValidateSalesOrderForOutbound(salesOrder);
        return salesOrder;
    }

    public async Task<(IReadOnlyDictionary<long, MaterialRef> MaterialLabels, IReadOnlyDictionary<long, ProductRef> ProductLabels)>
        ResolvePurchaseInboundLabelsAsync(
        PurchaseInboundCreationCommand command,
        PurchaseOrder order,
        CancellationToken cancellationToken = default)
    {
        await ValidateWarehouseAsync(command.WarehouseId, cancellationToken);

        var materialIds = new List<long>();
        var productIds = new List<long>();
        foreach (var lineCommand in command.Lines)
        {
            var poLine = order.Lines.FirstOrDefault(x => x.Id == lineCommand.PurchaseOrderLineId && !x.IsDeleted)
                ?? throw new StockInboundDomainException("采购明细不存在");

            if (poLine.LineType == PurchaseOrderLine.LineTypeMaterial && poLine.MaterialId.HasValue)
            {
                await ValidatePurchaseOrderLineMaterialAsync(poLine.MaterialId.Value, poLine.UomId, cancellationToken);
                materialIds.Add(poLine.MaterialId.Value);
            }
            else if (poLine.LineType == PurchaseOrderLine.LineTypeProduct && poLine.ProductId.HasValue)
            {
                await ValidateProductStockableAsync(poLine.ProductId.Value, poLine.UomId, cancellationToken);
                productIds.Add(poLine.ProductId.Value);
            }
        }

        var materials = materialIds.Count == 0
            ? new Dictionary<long, MaterialRef>()
            : await GetMaterialLabelsAsync(materialIds, cancellationToken);
        var products = productIds.Count == 0
            ? new Dictionary<long, ProductRef>()
            : await GetProductLabelsAsync(productIds, cancellationToken);
        return (materials, products);
    }
}
