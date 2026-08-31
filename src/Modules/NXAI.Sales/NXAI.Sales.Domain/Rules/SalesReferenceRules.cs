using NXAI.Sales.Domain.Exceptions;
using NXAI.Sales.Domain.Models;

namespace NXAI.Sales.Domain.Rules;

public static class SalesReferenceRules
{
    public const int BomTypeSalesKit = 2;

    public static void ValidateServiceRegion(ServiceRegionRef region)
    {
        if (!region.Status)
        {
            throw new SalesOrderDomainException($"服务区域[{region.Code}]已停用");
        }
    }

    public static void ValidateProductFulfillable(ProductRef product, UnitRef unit)
    {
        _ = unit;

        if (!product.IsSaleable)
        {
            throw new SalesOrderDomainException($"产品[{product.Code}]不可销售");
        }

        if (!product.Status)
        {
            throw new SalesOrderDomainException($"产品[{product.Code}]已停用");
        }

        if (!product.IsStockable)
        {
            throw new SalesOrderDomainException($"产品[{product.Code}]未启用库存管理，不可销售履约");
        }
    }

    public static SalesOrderLineSnapshotInfo BuildLineSnapshot(ProductRef product, UnitRef unit) => new()
    {
        ProductCode = product.Code,
        ProductName = product.Name,
        UomSymbol = unit.Symbol,
        UomName = unit.Name,
    };

    public static SalesKitBomHeaderSnapshot ValidateSalesKitHeader(SalesKitBomHeaderRef bom)
    {
        if (bom.BomType != BomTypeSalesKit)
        {
            throw new SalesOrderDomainException("仅销售套装 BOM 可作为订单来源");
        }

        if (!bom.Status)
        {
            throw new SalesOrderDomainException($"销售套装[{bom.Code}]已停用");
        }

        return new SalesKitBomHeaderSnapshot
        {
            Id = bom.Id,
            Code = bom.Code,
            Name = bom.Name,
            Version = bom.Version,
        };
    }
}

public static class SalesOutboundBlockRules
{
    public static void EnsureNoActiveOutbound(bool hasActiveOutbound)
    {
        if (hasActiveOutbound)
        {
            throw new SalesOrderDomainException("存在未作废的出库单，请先作废后再修改单价或收货信息");
        }
    }
}
