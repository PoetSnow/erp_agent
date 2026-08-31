using NXAI.Customer.Domain.Aggregates;

namespace NXAI.Customer.Domain.Queries;

/// <summary>
/// 医学字典项查询 Port：分页搜索与列表展示，不含写库语义。
/// </summary>
public interface IMedicalDictItemQuery
{
    /// <summary>按条件分页搜索医学字典项。</summary>
    Task<PagedResult<MedicalDictItem>> SearchAsync(
        MedicalDictItemSearchCriteria criteria,
        CancellationToken cancellationToken = default);
}
