using NXAI.Customer.Domain.Aggregates;

namespace NXAI.Customer.Domain.Queries;

public class RegulationEntitlementSkuSearchCriteria
{
    public string? Keywords { get; set; }
    public bool? Status { get; set; }
    public int? SkuScope { get; set; }
    public int Skip { get; set; }
    public int Take { get; set; }
}

public class RegulationEntitlementOrderSearchCriteria
{
    public string? Keywords { get; set; }
    public long? CustomerId { get; set; }
    public int? Status { get; set; }
    public int Skip { get; set; }
    public int Take { get; set; }
}

public class RegulationEntitlementGrantSearchCriteria
{
    public long? CustomerId { get; set; }
    public int? Status { get; set; }
    public int Skip { get; set; }
    public int Take { get; set; }
}

public interface IRegulationEntitlementSkuQuery
{
    Task<PagedResult<RegulationEntitlementSku>> SearchAsync(RegulationEntitlementSkuSearchCriteria criteria, CancellationToken cancellationToken = default);
}

public interface IRegulationEntitlementOrderQuery
{
    Task<PagedResult<RegulationEntitlementOrder>> SearchAsync(RegulationEntitlementOrderSearchCriteria criteria, CancellationToken cancellationToken = default);
}

public interface IRegulationEntitlementGrantQuery
{
    Task<PagedResult<RegulationEntitlementGrant>> SearchAsync(RegulationEntitlementGrantSearchCriteria criteria, CancellationToken cancellationToken = default);
}
