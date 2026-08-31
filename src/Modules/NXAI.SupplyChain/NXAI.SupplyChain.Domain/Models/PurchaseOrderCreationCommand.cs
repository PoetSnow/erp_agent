using NXAI.SupplyChain.Domain.Aggregates;
using NXAI.SupplyChain.Domain.Exceptions;

namespace NXAI.SupplyChain.Domain.Models;

/// <summary>
/// 创建采购单的领域命令。
/// </summary>
public sealed record PurchaseOrderCreationCommand(
    string IdempotencyKey,
    long SupplierId,
    int PurchaseCategory,
    DateTime? ExpectedDate,
    string Remark,
    IReadOnlyList<PurchaseOrderLineCommand> Lines)
{
    public void EnsureValid()
    {
        if (string.IsNullOrWhiteSpace(IdempotencyKey))
        {
            throw new PurchaseOrderDomainException("幂等键不能为空");
        }

        if (IdempotencyKey.Length > PurchaseOrder.IdempotencyKey_MaxLength)
        {
            throw new PurchaseOrderDomainException("幂等键长度超限");
        }

        if (SupplierId <= 0)
        {
            throw new PurchaseOrderDomainException("供应商无效");
        }

        if (PurchaseCategory is not (PurchaseOrder.CategoryMaterial or PurchaseOrder.CategoryProduct or PurchaseOrder.CategoryMixed))
        {
            throw new PurchaseOrderDomainException("采购分类无效");
        }

        if (Lines is null || Lines.Count == 0)
        {
            throw new PurchaseOrderDomainException("采购明细不能为空");
        }

        foreach (var line in Lines)
        {
            line.EnsureValid();
        }

        ValidateCategoryMatchesLines();
    }

    private void ValidateCategoryMatchesLines()
    {
        var hasMaterial = Lines.Any(x => x.LineType == PurchaseOrderLine.LineTypeMaterial);
        var hasProduct = Lines.Any(x => x.LineType == PurchaseOrderLine.LineTypeProduct);

        switch (PurchaseCategory)
        {
            case PurchaseOrder.CategoryMaterial when hasProduct:
                throw new PurchaseOrderDomainException("物料采购单不可包含产品明细");
            case PurchaseOrder.CategoryProduct when hasMaterial:
                throw new PurchaseOrderDomainException("成品采购单不可包含物料明细");
            case PurchaseOrder.CategoryMixed when !hasMaterial || !hasProduct:
                throw new PurchaseOrderDomainException("混合采购单须同时包含物料与产品明细");
        }
    }
}
