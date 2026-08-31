using NXAI.SupplyChain.Application.Contracts.Dtos.PurchaseOrder;
using NXAI.SupplyChain.Application.Contracts.Enums;
using NXAI.SupplyChain.Domain.Aggregates;
using NXAI.SupplyChain.Domain.Models;

namespace NXAI.SupplyChain.Application.Mappers;

/// <summary>
/// Application 边界唯一映射：DTO → Domain Command（无 Domain↔EF 转换）。
/// </summary>
internal static class PurchaseOrderCommandMapper
{
    public static PurchaseOrderCreationCommand ToCreationCommand(PurchaseOrderCreationDto input)
    {
        var lines = input.Lines.Select(ToLineCommand).ToList();
        return new(
            input.IdempotencyKey,
            input.SupplierId,
            ResolveCategory(input.PurchaseCategory, lines),
            input.ExpectedDate,
            input.Remark,
            lines);
    }

    public static PurchaseOrderCreationCommand ToCreationCommand(MaterialPurchaseOrderCreationDto input)
    {
        var lines = input.Lines.Select(x => ToLineCommand(x, PurchaseOrderLineType.Material)).ToList();
        return new(
            input.IdempotencyKey,
            input.SupplierId,
            PurchaseOrder.CategoryMaterial,
            input.ExpectedDate,
            input.Remark,
            lines);
    }

    public static PurchaseOrderCreationCommand ToCreationCommand(ProductPurchaseOrderCreationDto input)
    {
        var lines = input.Lines.Select(x => ToLineCommand(x, PurchaseOrderLineType.Product)).ToList();
        return new(
            input.IdempotencyKey,
            input.SupplierId,
            PurchaseOrder.CategoryProduct,
            input.ExpectedDate,
            input.Remark,
            lines);
    }

    public static PurchaseOrderLineCommand ToLineCommand(PurchaseOrderLineCreationDto input) =>
        new(
            input.LineType,
            input.MaterialId,
            input.ProductId,
            input.Qty,
            input.UomId,
            input.UnitPrice,
            input.Remark,
            string.IsNullOrWhiteSpace(input.IdempotencyKey) ? null : input.IdempotencyKey);

    private static PurchaseOrderLineCommand ToLineCommand(
        MaterialPurchaseOrderLineCreationDto input,
        PurchaseOrderLineType lineType) =>
        new(
            (int)lineType,
            input.MaterialId,
            null,
            input.Qty,
            input.UomId,
            input.UnitPrice,
            input.Remark,
            string.IsNullOrWhiteSpace(input.IdempotencyKey) ? null : input.IdempotencyKey);

    private static PurchaseOrderLineCommand ToLineCommand(
        ProductPurchaseOrderLineCreationDto input,
        PurchaseOrderLineType lineType) =>
        new(
            (int)lineType,
            null,
            input.ProductId,
            input.Qty,
            input.UomId,
            input.UnitPrice,
            input.Remark,
            string.IsNullOrWhiteSpace(input.IdempotencyKey) ? null : input.IdempotencyKey);

    private static int ResolveCategory(int? purchaseCategory, IReadOnlyList<PurchaseOrderLineCommand> lines)
    {
        if (purchaseCategory is PurchaseOrder.CategoryMaterial
            or PurchaseOrder.CategoryProduct
            or PurchaseOrder.CategoryMixed)
        {
            return purchaseCategory.Value;
        }

        var hasMaterial = lines.Any(x => x.LineType == PurchaseOrderLine.LineTypeMaterial);
        var hasProduct = lines.Any(x => x.LineType == PurchaseOrderLine.LineTypeProduct);
        return hasMaterial && hasProduct
            ? PurchaseOrder.CategoryMixed
            : hasProduct
                ? PurchaseOrder.CategoryProduct
                : PurchaseOrder.CategoryMaterial;
    }
}
