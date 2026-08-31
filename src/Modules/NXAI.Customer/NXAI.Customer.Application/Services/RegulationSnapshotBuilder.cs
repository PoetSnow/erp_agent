using System.Globalization;
using Microsoft.Extensions.Options;
using NXAI.Customer.Application.Contracts.Dtos;
using NXAI.Customer.Application.Contracts.Interfaces;
using NXAI.Customer.Application.Contracts.Options;
using NXAI.Customer.Domain.Queries;
using NXAI.Customer.Domain.Repositories;

namespace NXAI.Customer.Application.Services;

public sealed class RegulationSnapshotBuilder(
    IRegulationStrategyRepository strategyRepo,
    IRegulationMatchRuleRepository ruleRepo,
    IRegulationRuleOutputRepository outputRepo,
    IDiagnosisMatchDimensionQuery dimensionQuery,
    IBrainRegulationConfigClient checksumClient,
    ILlmPromptSnapshotResolver llmPromptResolver,
    IOptions<NXAIDeploymentOptions> deploymentOptions,
    ITenantRuntimeContext tenantRuntime) : AbstractAppService, IRegulationSnapshotBuilder
{
    public async Task<RegulationSnapshotPayloadDto?> BuildFromStrategyIdAsync(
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

        var dimensions = await dimensionQuery.SearchAsync(new DiagnosisMatchDimensionSearchCriteria
        {
            Skip = 0,
            Take = 500,
        }, cancellationToken);

        var publishedAt = DateTime.UtcNow;
        var version = string.IsNullOrWhiteSpace(strategy.Version)
            ? publishedAt.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture)
            : strategy.Version;

        var llmPrompt = await llmPromptResolver.ResolveForSnapshotAsync(strategy.CustomerId, cancellationToken);

        var payload = new RegulationSnapshotPayloadDto
        {
            SchemaVersion = 2,
            SnapshotId = Guid.NewGuid().ToString("N"),
            Version = version,
            TenantId = ResolveTenantId(),
            TenantCode = deploymentOptions.Value.IsPrivateTenant && tenantRuntime.IsConfigured
                ? tenantRuntime.TenantCode
                : "central",
            ScopeType = strategy.ScopeType,
            LegacyCustomerId = strategy.CustomerId,
            DeviceModelMaterialId = strategy.DeviceModelMaterialId,
            Strategy = new RegulationSnapshotStrategyDto
            {
                Id = strategy.Id,
                Code = strategy.Code,
                Name = strategy.Name,
                ScopeType = strategy.ScopeType,
                CustomerId = strategy.CustomerId,
                DeviceModelMaterialId = strategy.DeviceModelMaterialId,
                PipelineType = strategy.PipelineType,
                CapabilityConfig = RegulationJsonSerializer.DeserializeCapability(strategy.CapabilityConfigJson),
                LlmConfig = RegulationJsonSerializer.DeserializeLlm(strategy.LlmConfigJson),
                Version = version,
            },
            Rules = rules.Where(x => x.Status).Select(rule => new RegulationSnapshotRuleDto
            {
                Id = rule.Id,
                Code = rule.Code,
                Name = rule.Name,
                Priority = rule.Priority,
                MatchMode = rule.MatchMode,
                Conditions = RegulationJsonSerializer.DeserializeConditions(rule.ConditionsJson),
                Outputs = outputsByRule.TryGetValue(rule.Id, out var list)
                    ? list.Where(x => x.Status).Select(o =>
                    {
                        var binding = RegulationJsonSerializer.DeserializeOutputBinding(o.PresetJson);
                        return new RegulationSnapshotRuleOutputDto
                        {
                            Id = o.Id,
                            ItemType = o.ItemType,
                            Title = o.Title,
                            Content = o.Content,
                            PresetJson = o.PresetJson,
                            RelatedMaterialId = o.RelatedMaterialId,
                            DimensionCode = binding?.DimensionCode ?? string.Empty,
                            MatchValue = binding?.MatchValue ?? string.Empty,
                            DimensionItemId = binding?.DimensionItemId,
                            SortNo = o.SortNo,
                        };
                    }).ToList()
                    : [],
            }).ToList(),
            Dimensions = dimensions.Items.Where(x => x.Status && !x.IsDeleted).Select(d => new RegulationSnapshotDimensionDto
            {
                Id = d.Id,
                Code = d.Code,
                Name = d.Name,
                Modality = d.Modality,
                Cardinality = d.Cardinality,
                ValueSource = d.ValueSource,
                ReportFieldKey = d.ReportFieldKey,
                DictCode = d.DictCode,
            }).ToList(),
            LlmPrompt = llmPrompt,
            PublishedAt = publishedAt,
        };

        payload.Checksum = checksumClient.ComputeChecksum(payload);
        return payload;
    }

    private string ResolveTenantId()
    {
        if (deploymentOptions.Value.IsPrivateTenant && tenantRuntime.IsConfigured)
        {
            return string.IsNullOrWhiteSpace(tenantRuntime.TenantCode)
                ? $"tenant-{tenantRuntime.CustomerId}"
                : $"tenant-{tenantRuntime.TenantCode}";
        }

        return "central";
    }
}
