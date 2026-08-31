using NXAI.SupplyChain.Domain.Exceptions;
using NXAI.SupplyChain.Domain.Models;

namespace NXAI.SupplyChain.Domain.Rules;

/// <summary>
/// 供应链引用规则：纯函数，不发起 I/O。
/// </summary>
public static class SupplyChainReferenceRules
{
    public const int SupplySourceManufactured = 1;
    public const int SupplySourcePurchased = 2;

    public static void ValidateSupplier(SupplierRef supplier) =>
        _ = supplier;

    public static void ValidateWarehouse(WarehouseRef warehouse)
    {
        if (!warehouse.Status)
        {
            throw new PurchaseOrderDomainException($"仓库[{warehouse.Code}]已停用");
        }
    }

    public static void ValidateUnit(UnitRef unit)
    {
        _ = unit;
    }

    public static void ValidateMaterialForPurchase(MaterialRef material, UnitRef unit)
    {
        ValidateUnit(unit);

        if (!material.IsPurchasable)
        {
            throw new PurchaseOrderDomainException($"物料[{material.Code}]不可采购");
        }

        if (!material.Status)
        {
            throw new PurchaseOrderDomainException($"物料[{material.Code}]已停用");
        }
    }

    public static void ValidateProductForPurchase(ProductRef product, UnitRef unit)
    {
        ValidateUnit(unit);

        if (!product.IsPurchasable)
        {
            throw new PurchaseOrderDomainException($"产品[{product.Code}]不可采购");
        }

        if (!product.Status)
        {
            throw new PurchaseOrderDomainException($"产品[{product.Code}]已停用");
        }

        if (product.SupplySource == SupplySourceManufactured)
        {
            throw new PurchaseOrderDomainException($"产品[{product.Code}]为自制，不可采购");
        }
    }

    public static void ValidateProductStockable(ProductRef product, UnitRef unit)
    {
        ValidateProductForPurchase(product, unit);

        if (!product.IsStockable)
        {
            throw new PurchaseOrderDomainException($"产品[{product.Code}]未启用库存管理，不可入库");
        }
    }

    public static void ValidateProductProductionInbound(ProductRef product, UnitRef unit)
    {
        ValidateUnit(unit);

        if (!product.Status)
        {
            throw new PurchaseOrderDomainException($"产品[{product.Code}]已停用");
        }

        if (!product.IsStockable)
        {
            throw new PurchaseOrderDomainException($"产品[{product.Code}]未启用库存管理，不可入库");
        }

        if (product.SupplySource == SupplySourcePurchased)
        {
            throw new PurchaseOrderDomainException($"产品[{product.Code}]为外购品，不可生产入库");
        }
    }

    public static void ValidateSalesOrderForOutbound(FulfillmentSalesOrderSnapshot salesOrder)
    {
        const int statusConfirmed = 2;
        const int statusPartialShipped = 3;

        if (salesOrder.Status is not (statusConfirmed or statusPartialShipped))
        {
            throw new StockOutboundDomainException("仅已确认的销售单可出库");
        }
    }
}
