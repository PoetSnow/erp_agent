namespace NXAI.SupplyChain.Domain.ValueObjects;

/// <summary>
/// 入库单号：IN + yyyyMMdd + 4 位序号
/// </summary>
public readonly record struct StockInboundNumber(string Value)
{
    public static StockInboundNumber Create(DateTime inboundDate, int dailySequence)
    {
        if (dailySequence <= 0 || dailySequence > 9999)
        {
            throw new ArgumentOutOfRangeException(nameof(dailySequence));
        }

        return new StockInboundNumber($"{BuildDatePrefix(inboundDate)}{dailySequence:0000}");
    }

    public static string BuildDatePrefix(DateTime inboundDate) =>
        $"IN{inboundDate:yyyyMMdd}";
}
