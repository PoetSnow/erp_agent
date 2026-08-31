using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NXAI.Customer.Domain.Aggregates;
using NXAI.Customer.Domain.Repositories;
using NXAI.Customer.Infrastructure.Persistence;

namespace NXAI.Customer.Infrastructure.Repositories;

internal sealed class RegulationStrategyRepository(
    IEfBasicRepository<RegulationStrategy> repo,
    IEfRepository<RegulationStrategy> efRepo) : IRegulationStrategyRepository
{
    public Task<RegulationStrategy?> GetAsync(long id, CancellationToken cancellationToken = default) =>
        repo.GetAsync(id, cancellationToken: cancellationToken);

    public Task<RegulationStrategy?> GetForWriteAsync(long id, CancellationToken cancellationToken = default) =>
        repo.GetAsync(id, writeDb: true, cancellationToken: cancellationToken);

    public Task<bool> ExistsByCodeAsync(string code, long? excludeId, CancellationToken cancellationToken = default) =>
        excludeId.HasValue
            ? repo.AnyAsync(x => x.Code == code && x.Id != excludeId, cancellationToken: cancellationToken)
            : repo.AnyAsync(x => x.Code == code, cancellationToken: cancellationToken);

    public Task InsertAsync(RegulationStrategy entity, CancellationToken cancellationToken = default) =>
        repo.InsertAsync(entity, cancellationToken);

    public Task UpdateAsync(RegulationStrategy entity, CancellationToken cancellationToken = default) =>
        repo.UpdateAsync(entity, cancellationToken);

    public Task DeleteAsync(long[] ids, CancellationToken cancellationToken = default) =>
        efRepo.ExecuteDeleteAsync(x => ids.Contains(x.Id), cancellationToken);

    public async Task DeactivateOtherCustomerStrategiesAsync(
        long customerId,
        long keepStrategyId,
        CancellationToken cancellationToken = default)
    {
        var others = await repo.Where(x =>
                !x.IsDeleted
                && x.ScopeType == Domain.Rules.RegulationTemplateScopeTypes.Customer
                && x.CustomerId == customerId
                && x.Id != keepStrategyId
                && x.IsActive)
            .ToListAsync(cancellationToken);

        if (others.Count == 0)
        {
            return;
        }

        foreach (var item in others)
        {
            item.IsActive = false;
            await repo.UpdateAsync(item, cancellationToken);
        }
    }

    public async Task<RegulationStrategy?> ResolveActiveCustomerStrategyAsync(
        long customerId,
        long? deviceModelMaterialId,
        CancellationToken cancellationToken = default)
    {
        var scope = Domain.Rules.RegulationTemplateScopeTypes.Customer;
        if (deviceModelMaterialId.HasValue)
        {
            var specific = await FindActiveAsync(
                x => x.ScopeType == scope && x.CustomerId == customerId && x.DeviceModelMaterialId == deviceModelMaterialId,
                cancellationToken);
            if (specific is not null)
            {
                return specific;
            }
        }

        return await FindActiveAsync(
            x => x.ScopeType == scope && x.CustomerId == customerId && x.DeviceModelMaterialId == null,
            cancellationToken);
    }

    public async Task<RegulationStrategy?> ResolveGlobalStrategyAsync(
        long? deviceModelMaterialId,
        CancellationToken cancellationToken = default)
    {
        var scope = Domain.Rules.RegulationTemplateScopeTypes.Global;
        if (deviceModelMaterialId.HasValue)
        {
            var specific = await FindActiveAsync(
                x => x.ScopeType == scope && x.DeviceModelMaterialId == deviceModelMaterialId,
                cancellationToken);
            if (specific is not null)
            {
                return specific;
            }
        }

        return await FindActiveAsync(
            x => x.ScopeType == scope && x.IsDefault,
            cancellationToken);
    }

    private Task<RegulationStrategy?> FindActiveAsync(
        System.Linq.Expressions.Expression<Func<RegulationStrategy, bool>> predicate,
        CancellationToken cancellationToken) =>
        repo.Where(predicate)
            .Where(x => x.IsActive && x.Status && !x.IsDeleted)
            .OrderByDescending(x => x.ModifyTime)
            .FirstOrDefaultAsync(cancellationToken);
}

internal sealed class RegulationMatchRuleRepository(
    IEfBasicRepository<RegulationMatchRule> repo,
    IEfRepository<RegulationMatchRule> efRepo) : IRegulationMatchRuleRepository
{
    public Task<RegulationMatchRule?> GetAsync(long id, CancellationToken cancellationToken = default) =>
        repo.GetAsync(id, cancellationToken: cancellationToken);

    public Task<RegulationMatchRule?> GetForWriteAsync(long id, CancellationToken cancellationToken = default) =>
        repo.GetAsync(id, writeDb: true, cancellationToken: cancellationToken);

    public Task InsertAsync(RegulationMatchRule entity, CancellationToken cancellationToken = default) =>
        repo.InsertAsync(entity, cancellationToken);

    public Task UpdateAsync(RegulationMatchRule entity, CancellationToken cancellationToken = default) =>
        repo.UpdateAsync(entity, cancellationToken);

    public Task DeleteAsync(long[] ids, CancellationToken cancellationToken = default) =>
        efRepo.ExecuteDeleteAsync(x => ids.Contains(x.Id), cancellationToken);

    public Task DeleteByStrategyIdAsync(long strategyId, CancellationToken cancellationToken = default) =>
        efRepo.ExecuteDeleteAsync(x => x.StrategyId == strategyId, cancellationToken);

    public async Task<IReadOnlyList<RegulationMatchRule>> ListByStrategyIdAsync(
        long strategyId,
        CancellationToken cancellationToken = default) =>
        await repo.Where(x => x.StrategyId == strategyId && !x.IsDeleted)
            .OrderBy(x => x.Priority)
            .ThenBy(x => x.Id)
            .ToListAsync(cancellationToken);
}

internal sealed class RegulationRuleOutputRepository(
    IEfBasicRepository<RegulationRuleOutput> repo,
    IEfRepository<RegulationRuleOutput> efRepo) : IRegulationRuleOutputRepository
{
    public Task<RegulationRuleOutput?> GetAsync(long id, CancellationToken cancellationToken = default) =>
        repo.GetAsync(id, cancellationToken: cancellationToken);

    public Task<RegulationRuleOutput?> GetForWriteAsync(long id, CancellationToken cancellationToken = default) =>
        repo.GetAsync(id, writeDb: true, cancellationToken: cancellationToken);

    public Task InsertAsync(RegulationRuleOutput entity, CancellationToken cancellationToken = default) =>
        repo.InsertAsync(entity, cancellationToken);

    public Task UpdateAsync(RegulationRuleOutput entity, CancellationToken cancellationToken = default) =>
        repo.UpdateAsync(entity, cancellationToken);

    public Task DeleteAsync(long[] ids, CancellationToken cancellationToken = default) =>
        efRepo.ExecuteDeleteAsync(x => ids.Contains(x.Id), cancellationToken);

    public Task DeleteByRuleIdsAsync(IEnumerable<long> ruleIds, CancellationToken cancellationToken = default)
    {
        var idList = ruleIds.ToList();
        return idList.Count == 0
            ? Task.CompletedTask
            : efRepo.ExecuteDeleteAsync(x => idList.Contains(x.RuleId), cancellationToken);
    }

    public async Task<IReadOnlyList<RegulationRuleOutput>> ListByRuleIdAsync(
        long ruleId,
        CancellationToken cancellationToken = default) =>
        await repo.Where(x => x.RuleId == ruleId && !x.IsDeleted)
            .OrderBy(x => x.SortNo)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<RegulationRuleOutput>> ListByRuleIdsAsync(
        IEnumerable<long> ruleIds,
        CancellationToken cancellationToken = default)
    {
        var idList = ruleIds.ToList();
        if (idList.Count == 0)
        {
            return [];
        }

        return await repo.Where(x => idList.Contains(x.RuleId) && !x.IsDeleted)
            .OrderBy(x => x.RuleId)
            .ThenBy(x => x.SortNo)
            .ToListAsync(cancellationToken);
    }
}
