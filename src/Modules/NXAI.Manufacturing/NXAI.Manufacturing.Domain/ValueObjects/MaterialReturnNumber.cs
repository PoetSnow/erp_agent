namespace NXAI.Manufacturing.Domain.ValueObjects;

/// <summary>
/// 生产退料单号值对象，格式 <c>MR{yyyyMMdd}{0001-9999}</c>。
/// </summary>
/// <param name="Value">完整单号字符串。</param>
public readonly record struct MaterialReturnNumber(string Value)
{
    /// <summary>
    /// 根据业务日期与当日序号生成退料单号。
    /// </summary>
    /// <param name="returnDate">退料业务日期（决定日期前缀）。</param>
    /// <param name="dailySequence">当日第几单（1–9999）。</param>
    /// <returns>退料单号值对象。</returns>
    /// <exception cref="ArgumentOutOfRangeException">序号超出 1–9999。</exception>
    public static MaterialReturnNumber Create(DateTime returnDate, int dailySequence)
    {
        if (dailySequence <= 0 || dailySequence > 9999)
        {
            throw new ArgumentOutOfRangeException(nameof(dailySequence));
        }

        return new MaterialReturnNumber($"{BuildDatePrefix(returnDate)}{dailySequence:0000}");
    }

    /// <summary>构建日期前缀，例如 <c>MR20260527</c>。</summary>
    /// <param name="returnDate">退料业务日期。</param>
    public static string BuildDatePrefix(DateTime returnDate) => $"MR{returnDate:yyyyMMdd}";
}
