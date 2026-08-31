using NXAI.SupplyChain.Domain.Exceptions;

namespace NXAI.SupplyChain.Domain.ValueObjects;

/// <summary>
/// 采购单号值对象（格式规则由领域定义，序号由基础设施分配）。
/// </summary>
public sealed record PurchaseOrderNumber
{
    public const int MaxLength = 32;
    public const string Prefix = "PO";

    public string Value { get; }

    private PurchaseOrderNumber(string value) => Value = value;

    public static PurchaseOrderNumber Create(DateTime orderDate, int dailySequence)
    {
        if (dailySequence <= 0)
        {
            throw new PurchaseOrderDomainException("采购单序号无效");
        }

        var value = $"{Prefix}{orderDate:yyyyMMdd}{dailySequence:D4}";
        return FromExisting(value);
    }

    public static PurchaseOrderNumber FromExisting(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new PurchaseOrderDomainException("采购单号不能为空");
        }

        if (value.Length > MaxLength)
        {
            throw new PurchaseOrderDomainException("采购单号长度超限");
        }

        return new PurchaseOrderNumber(value);
    }

    public static string BuildDatePrefix(DateTime orderDate) => $"{Prefix}{orderDate:yyyyMMdd}";

    public override string ToString() => Value;
}
