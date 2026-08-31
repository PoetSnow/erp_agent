using NXAI.SupplyChain.Domain.Aggregates;
using NXAI.SupplyChain.Domain.Exceptions;

namespace NXAI.SupplyChain.Domain.Models;

/// <summary>
/// 追加/创建采购明细的领域命令（Application 只做 DTO → Command 一次映射）。
/// </summary>
public sealed record PurchaseOrderLineCommand(
    int LineType,
    long? MaterialId,
    long? ProductId,
    decimal Qty,
    long UomId,
    decimal? UnitPrice,
    string Remark,
    string? IdempotencyKey = null)
{
    public void EnsureValid()
    {
        if (LineType != PurchaseOrderLine.LineTypeMaterial && LineType != PurchaseOrderLine.LineTypeProduct)
        {
            throw new PurchaseOrderDomainException("采购明细行类型无效");
        }

        if (LineType == PurchaseOrderLine.LineTypeMaterial)
        {
            if (MaterialId is null or <= 0)
            {
                throw new PurchaseOrderDomainException("物料无效");
            }

            if (ProductId is > 0)
            {
                throw new PurchaseOrderDomainException("物料行不可指定产品");
            }
        }
        else
        {
            if (ProductId is null or <= 0)
            {
                throw new PurchaseOrderDomainException("产品无效");
            }

            if (MaterialId is > 0)
            {
                throw new PurchaseOrderDomainException("产品行不可指定物料");
            }
        }

        if (UomId <= 0)
        {
            throw new PurchaseOrderDomainException("计量单位无效");
        }

        if (Qty <= 0)
        {
            throw new PurchaseOrderDomainException("采购数量须大于 0");
        }

        if (IdempotencyKey?.Length > PurchaseOrder.IdempotencyKey_MaxLength)
        {
            throw new PurchaseOrderDomainException("明细幂等键长度超限");
        }
    }
}
