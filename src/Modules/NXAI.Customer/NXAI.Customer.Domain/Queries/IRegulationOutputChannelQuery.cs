using NXAI.Customer.Domain.Aggregates;

namespace NXAI.Customer.Domain.Queries;

/// <summary>
/// 调理推荐输出维度查询。
/// </summary>
public interface IRegulationOutputChannelQuery
{
    Task<PagedResult<RegulationOutputChannel>> SearchAsync(
        RegulationOutputChannelSearchCriteria criteria,
        CancellationToken cancellationToken = default);
}
