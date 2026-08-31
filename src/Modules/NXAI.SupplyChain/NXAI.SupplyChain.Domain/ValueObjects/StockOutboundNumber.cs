namespace NXAI.SupplyChain.Domain.ValueObjects;

public readonly record struct StockOutboundNumber(string Value)
{
    public static StockOutboundNumber Create(DateTime outboundDate, int dailySequence)
    {
        if (dailySequence <= 0 || dailySequence > 9999)
        {
            throw new ArgumentOutOfRangeException(nameof(dailySequence));
        }

        return new StockOutboundNumber($"{BuildDatePrefix(outboundDate)}{dailySequence:0000}");
    }

    public static string BuildDatePrefix(DateTime outboundDate) => $"OUT{outboundDate:yyyyMMdd}";
}
