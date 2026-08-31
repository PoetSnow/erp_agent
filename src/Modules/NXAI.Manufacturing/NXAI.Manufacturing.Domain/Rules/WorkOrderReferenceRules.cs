using NXAI.Manufacturing.Domain.Exceptions;
using NXAI.Manufacturing.Domain.Models;

namespace NXAI.Manufacturing.Domain.Rules;

/// <summary>
/// 工单引用规则：纯函数，不发起 I/O。
/// </summary>
public static class WorkOrderReferenceRules
{
    public const int BomTypeManufacturing = 1;
    public const int SupplySourceManufactured = 1;
    public const int SupplySourcePurchased = 2;

    /// <summary>校验创建/修改工单时的产品、BOM、仓库引用。</summary>
    public static void Validate(
        ProductRef product,
        BomHeaderRef bom,
        WarehouseRef issueWarehouse,
        WarehouseRef receiptWarehouse)
    {
        if (!product.IsProducible)
        {
            throw new WorkOrderDomainException($"产品[{product.Code}]不可生产");
        }

        if (!product.Status)
        {
            throw new WorkOrderDomainException($"产品[{product.Code}]已停用");
        }

        if (bom.BomType != BomTypeManufacturing)
        {
            throw new WorkOrderDomainException("请选择生产 BOM，不能选销售套装");
        }

        if (bom.OutputProductId != product.Id)
        {
            throw new WorkOrderDomainException("生产 BOM 与生产成品不匹配");
        }

        if (!issueWarehouse.Status)
        {
            throw new WorkOrderDomainException($"仓库[{issueWarehouse.Code}]已停用");
        }

        if (!receiptWarehouse.Status)
        {
            throw new WorkOrderDomainException($"仓库[{receiptWarehouse.Code}]已停用");
        }
    }

    /// <summary>校验成品 Unit 批量入库时的产品属性。</summary>
    public static void ValidateProductionInboundProduct(ProductRef product)
    {
        if (!product.Status)
        {
            throw new ProductUnitDomainException($"产品[{product.Code}]已停用");
        }

        if (!product.IsStockable)
        {
            throw new ProductUnitDomainException($"产品[{product.Code}]未启用库存管理，不可入库");
        }

        if (product.SupplySource == SupplySourcePurchased)
        {
            throw new ProductUnitDomainException($"产品[{product.Code}]为外购品，不可生产入库");
        }
    }
}
