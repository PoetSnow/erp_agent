namespace NXAI.Sales.Domain.ValueObjects;

public readonly record struct SalesOrderNumber(string Value)
{
    public static SalesOrderNumber Create(DateTime orderDate, int dailySequence)
    {
        if (dailySequence <= 0 || dailySequence > 9999)
        {
            throw new ArgumentOutOfRangeException(nameof(dailySequence));
        }

        return new SalesOrderNumber($"{BuildDatePrefix(orderDate)}{dailySequence:0000}");
    }

    public static string BuildDatePrefix(DateTime orderDate) => $"SO{orderDate:yyyyMMdd}";
}
