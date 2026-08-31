using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NXAI.Customer.Application.Contracts.Interfaces;
using NXAI.Customer.Application.Contracts.Options;
using NXAI.Customer.Domain.Aggregates.Tenant;
using NXAI.Customer.Domain.Repositories;

namespace NXAI.Customer.Application.Services;

public sealed class RegulationPublishService(
    IRegulationSnapshotBuilder snapshotBuilder,
    IRegulationStrategyRepository strategyRepo,
    IRegulationStrategyBundleService bundleService,
    RegulationEntitlementQuotaValidator entitlementQuotaValidator,
    IBrainRegulationConfigClient brainClient,
    ITenantRegulationPublishOutboxWriter outboxWriter,
    ITenantRegulationPublishOutboxRepository outboxRepo,
    ITenantRuntimeContext tenantRuntime,
    IOptions<NXAIDeploymentOptions> deploymentOptions,
    IOptions<NXAIBrainOptions> brainOptions,
    ILogger<RegulationPublishService> logger) : AbstractAppService, IRegulationPublishService
{
    public async Task<ServiceResult> PublishStrategyAsync(long strategyId, CancellationToken cancellationToken = default)
    {
        var strategy = await strategyRepo.GetAsync(strategyId, cancellationToken);
        if (strategy is null)
        {
            return Problem(HttpStatusCode.NotFound, "调理策略不存在");
        }

        if (!strategy.IsActive)
        {
            return Problem(HttpStatusCode.BadRequest, "仅允许发布当前启用的调理策略");
        }

        var bundle = await bundleService.GetBundleAsync(strategyId, cancellationToken);
        if (bundle is not null)
        {
            var quotaProblem = await entitlementQuotaValidator.ValidateBundleAsync(
                strategy,
                new RegulationStrategyBundleSaveDto
                {
                    Strategy = Mapper.Map<RegulationStrategyUpdationDto>(bundle.Strategy),
                    Rules = bundle.Rules.Select(r => new RegulationMatchRuleBundleSaveDto
                    {
                        Id = r.Rule.Id,
                        Code = r.Rule.Code,
                        Name = r.Rule.Name,
                        Priority = r.Rule.Priority,
                        MatchMode = r.Rule.MatchMode,
                        Conditions = r.Rule.Conditions,
                        Status = r.Rule.Status,
                        Remark = r.Rule.Remark,
                        Outputs = r.Outputs.Select(o => new RegulationRuleOutputBundleSaveDto
                        {
                            Id = o.Id,
                            ItemType = o.ItemType,
                            Title = o.Title,
                            Content = o.Content,
                            PresetJson = o.PresetJson,
                            RelatedMaterialId = o.RelatedMaterialId,
                            DimensionCode = o.DimensionCode ?? string.Empty,
                            MatchValue = o.MatchValue ?? string.Empty,
                            DimensionItemId = o.DimensionItemId,
                            SortNo = o.SortNo,
                            Status = o.Status,
                        }).ToList(),
                    }).ToList(),
                },
                cancellationToken);
            if (quotaProblem is not null)
            {
                return Problem((HttpStatusCode)quotaProblem.Status, quotaProblem.Detail);
            }
        }

        var payload = await snapshotBuilder.BuildFromStrategyIdAsync(strategyId, cancellationToken);
        if (payload is null)
        {
            return Problem(HttpStatusCode.NotFound, "无法组装调理快照");
        }

        if (deploymentOptions.Value.IsPrivateTenant)
        {
            return await PublishPrivateTenantAsync(strategyId, payload, cancellationToken);
        }

        return await PublishPlatformAsync(payload, cancellationToken);
    }

    private async Task<ServiceResult> PublishPrivateTenantAsync(
        long strategyId,
        Application.Contracts.Dtos.RegulationSnapshotPayloadDto payload,
        CancellationToken cancellationToken)
    {
        if (!tenantRuntime.IsConfigured)
        {
            return Problem(HttpStatusCode.BadRequest, "租户运行时未 Provision，无法发布至 Brain");
        }

        var outboxId = await outboxWriter.EnqueueAsync(payload, strategyId, cancellationToken);
        var outbox = await outboxRepo.GetAsync(outboxId, cancellationToken);
        if (outbox is null)
        {
            return Problem(HttpStatusCode.InternalServerError, "Outbox 写入失败");
        }

        var (success, error) = await brainClient.PushRegulationSnapshotAsync(
            tenantRuntime.BrainBaseUrl,
            payload,
            cancellationToken);

        outbox.PushStatus = success ? TenantRegulationPublishStatus.Success : TenantRegulationPublishStatus.Retrying;
        outbox.PushedAt = success ? DateTime.UtcNow : null;
        outbox.LastErrorMessage = error ?? string.Empty;
        outbox.NextRetryTime = success ? null : DateTime.UtcNow.AddMinutes(1);
        outbox.RetryCount = success ? outbox.RetryCount : outbox.RetryCount + 1;
        outbox.ModifyTime = DateTime.UtcNow;
        await outboxRepo.UpdateAsync(outbox, cancellationToken);

        if (!success)
        {
            logger.LogWarning(
                "Brain 推送失败，已入 Outbox 待重试 OutboxId={OutboxId} Error={Error}",
                outbox.Id,
                error);
            return Problem(HttpStatusCode.BadGateway, $"Brain 推送失败：{error}（已写入 Outbox 待重试）");
        }

        return ServiceResult();
    }

    private async Task<ServiceResult> PublishPlatformAsync(
        Application.Contracts.Dtos.RegulationSnapshotPayloadDto payload,
        CancellationToken cancellationToken)
    {
        var (success, error) = await brainClient.PushRegulationSnapshotAsync(
            brainOptions.Value.BaseUrl,
            payload,
            cancellationToken);

        if (!success)
        {
            return Problem(HttpStatusCode.BadGateway, $"Brain 推送失败：{error}");
        }

        return ServiceResult();
    }
}

