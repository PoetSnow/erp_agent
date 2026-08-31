namespace NXAI.Manufacturing.Domain.Queries;

/// <summary>
/// 分页查询结果包装。
/// </summary>
/// <typeparam name="T">结果项类型。</typeparam>
public sealed class PagedResult<T>
{
    /// <summary>当前页数据项。</summary>
    public required IReadOnlyList<T> Items { get; init; }

    /// <summary>满足条件的总记录数。</summary>
    public int Total { get; init; }
}
