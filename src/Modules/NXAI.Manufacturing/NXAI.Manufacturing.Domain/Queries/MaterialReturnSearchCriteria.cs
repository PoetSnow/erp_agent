using NXAI.Manufacturing.Domain.Aggregates;

namespace NXAI.Manufacturing.Domain.Queries;

/// <summary>生产退料单分页查询条件。</summary>
public sealed class MaterialReturnSearchCriteria : PagedQueryCriteria
{
    /// <summary>按状态筛选（1=草稿，2=已过账）。</summary>
    public int? Status { get; init; }

    /// <summary>按工单 Id 筛选。</summary>
    public long? WorkOrderId { get; init; }

    /// <summary>退料单号关键字（前缀匹配）。</summary>
    public string? Keywords { get; init; }
}
