using NXAI.Customer.Domain.Aggregates;

namespace NXAI.Customer.Domain.Queries;

public sealed class RegulationStrategySearchCriteria : PagedQueryCriteria
{
    public string? Keywords { get; init; }
    public long? CustomerId { get; init; }
    public int? ScopeType { get; init; }
    public int? PipelineType { get; init; }
}

public interface IRegulationStrategyQuery
{
    Task<PagedResult<RegulationStrategy>> SearchAsync(
        RegulationStrategySearchCriteria criteria,
        CancellationToken cancellationToken = default);
}

public sealed class RegulationMatchRuleSearchCriteria : PagedQueryCriteria
{
    public long StrategyId { get; init; }
}

public interface IRegulationMatchRuleQuery
{
    Task<PagedResult<RegulationMatchRule>> SearchAsync(
        RegulationMatchRuleSearchCriteria criteria,
        CancellationToken cancellationToken = default);
}
