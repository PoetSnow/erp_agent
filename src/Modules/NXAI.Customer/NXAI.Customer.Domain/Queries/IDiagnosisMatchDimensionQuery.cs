using NXAI.Customer.Domain.Aggregates;

namespace NXAI.Customer.Domain.Queries;

/// <summary>
/// 诊断匹配维度查询 Port：分页搜索与列表展示，不含写库语义。
/// </summary>
public interface IDiagnosisMatchDimensionQuery
{
    /// <summary>按条件分页搜索诊断匹配维度。</summary>
    Task<PagedResult<DiagnosisMatchDimension>> SearchAsync(
        DiagnosisMatchDimensionSearchCriteria criteria,
        CancellationToken cancellationToken = default);
}
