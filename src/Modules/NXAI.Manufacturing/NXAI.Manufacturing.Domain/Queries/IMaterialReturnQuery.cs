using NXAI.Manufacturing.Domain.Aggregates;

namespace NXAI.Manufacturing.Domain.Queries;

/// <summary>生产退料单只读查询（分页列表，不含复杂组装）。</summary>
public interface IMaterialReturnQuery
{
    /// <summary>按条件分页搜索退料单头。</summary>
    Task<PagedResult<MaterialReturn>> SearchAsync(
        MaterialReturnSearchCriteria criteria,
        CancellationToken cancellationToken = default);
}
