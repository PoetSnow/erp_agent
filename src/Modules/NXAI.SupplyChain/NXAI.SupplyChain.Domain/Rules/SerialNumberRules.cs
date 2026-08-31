using NXAI.SupplyChain.Domain.Exceptions;

namespace NXAI.SupplyChain.Domain.Rules;

/// <summary>
/// 序列号数量与格式校验（纯函数，零 I/O）。
/// </summary>
public static class SerialNumberRules
{
    public static void EnsureRequiredForManagedItem(IReadOnlyList<string> serialNos, decimal qty, string itemLabel = "序列号管理项")
    {
        if (serialNos.Count == 0)
        {
            throw new StockInboundDomainException($"{itemLabel}必须录入序列号");
        }

        EnsureQtyMatches(serialNos, qty);
    }

    public static void EnsureNoSerialsForNonManagedItem(IReadOnlyList<string> serialNos, string itemLabel = "非序列号管理项")
    {
        if (serialNos.Count > 0)
        {
            throw new StockInboundDomainException($"{itemLabel}不可录入序列号");
        }
    }

    public static void EnsureQtyMatches(IReadOnlyList<string> serialNos, decimal qty)
    {
        if (serialNos.Count != (int)qty)
        {
            throw new InventorySerialDomainException("序列号数量必须与数量一致");
        }

        Normalize(serialNos);
    }

    public static List<string> Normalize(IReadOnlyList<string> serialNos)
    {
        if (serialNos.Count == 0)
        {
            throw new InventorySerialDomainException("序列号列表不能为空");
        }

        var normalized = serialNos
            .Select(x => x.Trim())
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .ToList();

        if (normalized.Count != serialNos.Count)
        {
            throw new InventorySerialDomainException("序列号不能为空");
        }

        if (normalized.Distinct(StringComparer.OrdinalIgnoreCase).Count() != normalized.Count)
        {
            throw new InventorySerialDomainException("序列号重复");
        }

        return normalized;
    }
}
