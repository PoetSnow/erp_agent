using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NXAI.Customer.Application.Contracts.Dtos;
using NXAI.Customer.Application.Contracts.Interfaces;
using NXAI.Customer.Application.Contracts.Options;
using NXAI.Customer.Domain.Aggregates.Tenant;
using NXAI.Customer.Domain.Repositories;

namespace NXAI.Customer.Application.HostedServices;

/// <summary>
/// 私有化租户：重试 tn_regulation_publish_outbox → Brain。
/// </summary>
public sealed class RegulationPublishOutboxWorker(
    IServiceProvider serviceProvider,
    IOptions<NXAIDeploymentOptions> deploymentOptions,
    ILogger<RegulationPublishOutboxWorker> logger) : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromSeconds(30);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!deploymentOptions.Value.IsPrivateTenant)
        {
            return;
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessBatchAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Regulation outbox worker batch failed");
            }

            await Task.Delay(Interval, stoppingToken);
        }
    }

    private async Task ProcessBatchAsync(CancellationToken cancellationToken)
    {
        using var scope = serviceProvider.CreateScope();
        var outboxRepo = scope.ServiceProvider.GetRequiredService<ITenantRegulationPublishOutboxRepository>();
        var brainClient = scope.ServiceProvider.GetRequiredService<IBrainRegulationConfigClient>();

        var pending = await outboxRepo.ListPendingAsync(20, cancellationToken);
        foreach (var item in pending)
        {
            var payload = JsonSerializer.Deserialize<RegulationSnapshotPayloadDto>(item.PayloadJson);
            if (payload is null)
            {
                item.PushStatus = TenantRegulationPublishStatus.Failed;
                item.LastErrorMessage = "Payload 反序列化失败";
                item.ModifyTime = DateTime.UtcNow;
                await outboxRepo.UpdateAsync(item, cancellationToken);
                continue;
            }

            var (success, error) = await brainClient.PushRegulationSnapshotAsync(item.BrainBaseUrl, payload, cancellationToken);
            item.PushStatus = success ? TenantRegulationPublishStatus.Success : TenantRegulationPublishStatus.Retrying;
            item.PushedAt = success ? DateTime.UtcNow : item.PushedAt;
            item.LastErrorMessage = error ?? string.Empty;
            item.RetryCount += 1;
            item.NextRetryTime = success ? null : DateTime.UtcNow.AddMinutes(Math.Min(item.RetryCount, 10));
            item.ModifyTime = DateTime.UtcNow;
            await outboxRepo.UpdateAsync(item, cancellationToken);
        }
    }
}
