using NXAI.SupplyChain.Domain.Exceptions;
using NXAI.SupplyChain.Domain.Models;

namespace NXAI.SupplyChain.Domain.Rules;

public static class InventoryBalanceRules
{
    public static void EnsureSufficient(
        InventoryBalanceSnapshot? balance,
        decimal requiredQty,
        string materialLabel,
        string? warehouseDisplayName = null)
    {
        var onHand = balance?.QtyOnHand ?? 0;
        if (onHand < requiredQty)
        {
            var warehousePrefix = string.IsNullOrWhiteSpace(warehouseDisplayName)
                ? string.Empty
                : $"仓库「{warehouseDisplayName}」中，";
            throw new InventoryDomainException(
                $"{warehousePrefix}物料「{materialLabel}」库存不足：需要 {requiredQty}，当前可用 {onHand}");
        }
    }

    public static void EnsureProductSufficient(
        InventoryBalanceSnapshot? balance,
        decimal requiredQty,
        string productLabel,
        string? warehouseDisplayName = null)
    {
        var onHand = balance?.QtyOnHand ?? 0;
        if (onHand < requiredQty)
        {
            var warehousePrefix = string.IsNullOrWhiteSpace(warehouseDisplayName)
                ? string.Empty
                : $"仓库「{warehouseDisplayName}」中，";
            var label = string.IsNullOrWhiteSpace(productLabel) ? "成品" : $"成品「{productLabel}」";
            throw new InventoryDomainException(
                $"{warehousePrefix}{label}库存不足：需要 {requiredQty}，当前可用 {onHand}");
        }
    }
}
