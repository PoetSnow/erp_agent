namespace NXAI.Customer.Application.Contracts.Dtos;

public class RegulationStrategySearchDto : SearchPagedDto
{
    public long? CustomerId { get; set; }
    public int? ScopeType { get; set; }
    public int? PipelineType { get; set; }
}

public class RegulationMatchRuleSearchDto : SearchPagedDto
{
    public long StrategyId { get; set; }
}

public class RegulationRuleOutputSearchDto : SearchPagedDto
{
    public long RuleId { get; set; }
}
