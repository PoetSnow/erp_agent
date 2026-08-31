using NXAI.Customer.Application.Contracts.Dtos;
using NXAI.Customer.Application.Contracts.Interfaces;
using NXAI.Customer.Domain.Repositories;

namespace NXAI.Customer.Application.Services;

public sealed class RegulationStrategyBundleService(
    IRegulationStrategyRepository strategyRepo,
    IRegulationMatchRuleRepository ruleRepo,
    IRegulationRuleOutputRepository outputRepo,
    RegulationEntitlementQuotaValidator entitlementQuotaValidator) : AbstractAppService, IRegulationStrategyBundleService
{
    public async Task<RegulationStrategyBundleDto?> GetBundleAsync(
        long strategyId,
        CancellationToken cancellationToken = default)
    {
        var strategy = await strategyRepo.GetAsync(strategyId, cancellationToken);
        if (strategy is null)
        {
            return null;
        }

        var rules = await ruleRepo.ListByStrategyIdAsync(strategyId, cancellationToken);
        var ruleIds = rules.Select(x => x.Id).ToList();
        var outputs = await outputRepo.ListByRuleIdsAsync(ruleIds, cancellationToken);
        var outputsByRule = outputs.GroupBy(x => x.RuleId).ToDictionary(g => g.Key, g => g.ToList());

        return new RegulationStrategyBundleDto
        {
            Strategy = RegulationStrategyService.MapToDto(strategy),
            Rules = rules.Select(rule => new RegulationMatchRuleBundleDto
            {
                Rule = RegulationMatchRuleService.MapToDto(rule),
                Outputs = outputsByRule.TryGetValue(rule.Id, out var list)
                    ? list.Select(RegulationRuleOutputService.MapToDto).ToList()
                    : [],
            }).ToList(),
        };
    }

    public async Task<ServiceResult> SaveBundleAsync(
        long strategyId,
        RegulationStrategyBundleSaveDto input,
        CancellationToken cancellationToken = default)
    {
        var strategy = await strategyRepo.GetForWriteAsync(strategyId, cancellationToken);
        if (strategy is null)
        {
            return Problem(HttpStatusCode.NotFound, "调理策略不存在");
        }

        input.Strategy.TrimStringFields();
        RegulationStrategyService.MapToEntity(input.Strategy, strategy);

        var quotaProblem = await entitlementQuotaValidator.ValidateBundleAsync(strategy, input, cancellationToken);
        if (quotaProblem is not null)
        {
            return Problem((HttpStatusCode)quotaProblem.Status, quotaProblem.Detail);
        }

        await strategyRepo.UpdateAsync(strategy, cancellationToken);
        await EnsureSingleActiveCustomerStrategyAsync(strategy, cancellationToken);

        var existingRules = await ruleRepo.ListByStrategyIdAsync(strategyId, cancellationToken);
        var existingRuleIds = existingRules.Select(x => x.Id).ToHashSet();
        var keptRuleIds = input.Rules.Where(x => x.Id.HasValue).Select(x => x.Id!.Value).ToHashSet();

        var deleteRuleIds = existingRuleIds.Except(keptRuleIds).ToArray();
        if (deleteRuleIds.Length > 0)
        {
            await outputRepo.DeleteByRuleIdsAsync(deleteRuleIds, cancellationToken);
            await ruleRepo.DeleteAsync(deleteRuleIds, cancellationToken);
        }

        foreach (var ruleInput in input.Rules)
        {
            RegulationMatchRule ruleEntity;
            if (ruleInput.Id is > 0 && existingRuleIds.Contains(ruleInput.Id.Value))
            {
                ruleEntity = (await ruleRepo.GetForWriteAsync(ruleInput.Id.Value, cancellationToken))!;
                ruleEntity.Code = ruleInput.Code;
                ruleEntity.Name = ruleInput.Name;
                ruleEntity.Priority = ruleInput.Priority;
                ruleEntity.MatchMode = (int)ruleInput.MatchMode;
                ruleEntity.ConditionsJson = RegulationJsonSerializer.SerializeConditions(ruleInput.Conditions);
                ruleEntity.Status = ruleInput.Status;
                ruleEntity.Remark = ruleInput.Remark;
                await ruleRepo.UpdateAsync(ruleEntity, cancellationToken);
            }
            else
            {
                ruleEntity = new Domain.Aggregates.RegulationMatchRule
                {
                    Id = IdGenerater.GetNextId(),
                    StrategyId = strategyId,
                    Code = ruleInput.Code,
                    Name = ruleInput.Name,
                    Priority = ruleInput.Priority,
                    MatchMode = (int)ruleInput.MatchMode,
                    ConditionsJson = RegulationJsonSerializer.SerializeConditions(ruleInput.Conditions),
                    Status = ruleInput.Status,
                    Remark = ruleInput.Remark,
                };
                await ruleRepo.InsertAsync(ruleEntity, cancellationToken);
            }

            var existingOutputs = await outputRepo.ListByRuleIdAsync(ruleEntity.Id, cancellationToken);
            var keptOutputIds = ruleInput.Outputs.Where(x => x.Id.HasValue).Select(x => x.Id!.Value).ToHashSet();
            var deleteOutputIds = existingOutputs.Select(x => x.Id).Except(keptOutputIds).ToArray();
            if (deleteOutputIds.Length > 0)
            {
                await outputRepo.DeleteAsync(deleteOutputIds, cancellationToken);
            }

            foreach (var outputInput in ruleInput.Outputs)
            {
                if (outputInput.Id is > 0 && existingOutputs.Any(x => x.Id == outputInput.Id))
                {
                    var outputEntity = await outputRepo.GetForWriteAsync(outputInput.Id.Value, cancellationToken);
                    if (outputEntity is null)
                    {
                        continue;
                    }

                    outputEntity.ItemType = (int)outputInput.ItemType;
                    outputEntity.Title = outputInput.Title;
                    outputEntity.Content = outputInput.Content;
                    outputEntity.PresetJson = RegulationJsonSerializer.SerializeOutputBinding(outputInput);
                    outputEntity.RelatedMaterialId = outputInput.RelatedMaterialId;
                    outputEntity.SortNo = outputInput.SortNo;
                    outputEntity.Status = outputInput.Status;
                    await outputRepo.UpdateAsync(outputEntity, cancellationToken);
                }
                else
                {
                    await outputRepo.InsertAsync(new Domain.Aggregates.RegulationRuleOutput
                    {
                        Id = IdGenerater.GetNextId(),
                        RuleId = ruleEntity.Id,
                        ItemType = (int)outputInput.ItemType,
                        Title = outputInput.Title,
                        Content = outputInput.Content,
                        PresetJson = RegulationJsonSerializer.SerializeOutputBinding(outputInput),
                        RelatedMaterialId = outputInput.RelatedMaterialId,
                        SortNo = outputInput.SortNo,
                        Status = outputInput.Status,
                    }, cancellationToken);
                }
            }
        }

        return ServiceResult();
    }

    private async Task EnsureSingleActiveCustomerStrategyAsync(
        Domain.Aggregates.RegulationStrategy strategy,
        CancellationToken cancellationToken)
    {
        if (!strategy.IsActive
            || strategy.ScopeType != Domain.Rules.RegulationTemplateScopeTypes.Customer
            || !strategy.CustomerId.HasValue)
        {
            return;
        }

        await strategyRepo.DeactivateOtherCustomerStrategiesAsync(
            strategy.CustomerId.Value,
            strategy.Id,
            cancellationToken);
    }
}
