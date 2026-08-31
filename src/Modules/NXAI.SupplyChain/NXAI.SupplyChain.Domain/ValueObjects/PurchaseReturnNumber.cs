namespace NXAI.SupplyChain.Domain.ValueObjects;

public readonly record struct PurchaseReturnNumber(string Value)
{
    public static PurchaseReturnNumber Create(DateTime returnDate, int dailySequence)
    {
        if (dailySequence <= 0 || dailySequence > 9999)
        {
            throw new ArgumentOutOfRangeException(nameof(dailySequence));
        }

        return new PurchaseReturnNumber($"{BuildDatePrefix(returnDate)}{dailySequence:0000}");
    }

    public static string BuildDatePrefix(DateTime returnDate) => $"PR{returnDate:yyyyMMdd}";
}
