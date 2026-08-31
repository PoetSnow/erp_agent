using NXAI.Customer.Domain.Aggregates;

namespace NXAI.Customer.Domain.Queries;

/// <summary>
/// 诊断匹配维度项查询 Port：分页搜索与列表展示，不含写库语义。
/// </summary>
public interface IDiagnosisMatchDimensionItemQuery
{
    /// <summary>按条件分页搜索诊断匹配维度项。</summary>
    Task<PagedResult<DiagnosisMatchDimensionItem>> SearchAsync(
        DiagnosisMatchDimensionItemSearchCriteria criteria,
        CancellationToken cancellationToken = default);
}
