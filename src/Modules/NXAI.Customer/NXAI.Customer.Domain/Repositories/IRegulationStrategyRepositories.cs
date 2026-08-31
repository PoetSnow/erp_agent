using NXAI.Customer.Domain.Aggregates;

namespace NXAI.Customer.Domain.Repositories;

public interface IRegulationStrategyRepository
{
    Task<RegulationStrategy?> GetAsync(long id, CancellationToken cancellationToken = default);
    Task<RegulationStrategy?> GetForWriteAsync(long id, CancellationToken cancellationToken = default);
    Task<bool> ExistsByCodeAsync(string code, long? excludeId, CancellationToken cancellationToken = default);
    Task DeactivateOtherCustomerStrategiesAsync(long customerId, long keepStrategyId, CancellationToken cancellationToken = default);
    Task InsertAsync(RegulationStrategy entity, CancellationToken cancellationToken = default);
    Task UpdateAsync(RegulationStrategy entity, CancellationToken cancellationToken = default);
    Task DeleteAsync(long[] ids, CancellationToken cancellationToken = default);
    Task<RegulationStrategy?> ResolveActiveCustomerStrategyAsync(long customerId, long? deviceModelMaterialId, CancellationToken cancellationToken = default);
    Task<RegulationStrategy?> ResolveGlobalStrategyAsync(long? deviceModelMaterialId, CancellationToken cancellationToken = default);
}

public interface IRegulationMatchRuleRepository
{
    Task<RegulationMatchRule?> GetAsync(long id, CancellationToken cancellationToken = default);
    Task<RegulationMatchRule?> GetForWriteAsync(long id, CancellationToken cancellationToken = default);
    Task InsertAsync(RegulationMatchRule entity, CancellationToken cancellationToken = default);
    Task UpdateAsync(RegulationMatchRule entity, CancellationToken cancellationToken = default);
    Task DeleteAsync(long[] ids, CancellationToken cancellationToken = default);
    Task DeleteByStrategyIdAsync(long strategyId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RegulationMatchRule>> ListByStrategyIdAsync(long strategyId, CancellationToken cancellationToken = default);
}

public interface IRegulationRuleOutputRepository
{
    Task<RegulationRuleOutput?> GetAsync(long id, CancellationToken cancellationToken = default);
    Task<RegulationRuleOutput?> GetForWriteAsync(long id, CancellationToken cancellationToken = default);
    Task InsertAsync(RegulationRuleOutput entity, CancellationToken cancellationToken = default);
    Task UpdateAsync(RegulationRuleOutput entity, CancellationToken cancellationToken = default);
    Task DeleteAsync(long[] ids, CancellationToken cancellationToken = default);
    Task DeleteByRuleIdsAsync(IEnumerable<long> ruleIds, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RegulationRuleOutput>> ListByRuleIdAsync(long ruleId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RegulationRuleOutput>> ListByRuleIdsAsync(IEnumerable<long> ruleIds, CancellationToken cancellationToken = default);
}
