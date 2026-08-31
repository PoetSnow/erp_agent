namespace NXAI.Manufacturing.Domain.Queries;

/// <summary>
/// 分页查询基类：统一 Skip/Take 分页参数。
/// </summary>
public class PagedQueryCriteria
{
    /// <summary>跳过记录数（偏移量）。</summary>
    public int Skip { get; init; }

    /// <summary>获取记录数（页大小）。</summary>
    public int Take { get; init; }
}
