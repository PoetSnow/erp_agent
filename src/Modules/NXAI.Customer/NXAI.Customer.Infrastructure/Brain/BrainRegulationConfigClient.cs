using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NXAI.Customer.Application.Contracts.Dtos;
using NXAI.Customer.Application.Contracts.Interfaces;
using NXAI.Customer.Application.Contracts.Options;
using NXAI.Customer.Domain.Aggregates.Tenant;
using NXAI.Customer.Domain.Repositories;
using NXAI.Infra.IdGenerater.Yitter;

namespace NXAI.Customer.Infrastructure.Brain;

/// <summary>
/// 推送 RegulationSnapshot 至 AI 大脑 Config API。
/// </summary>
internal sealed class BrainRegulationConfigClient(
    IHttpClientFactory httpClientFactory,
    IOptions<NXAIBrainOptions> brainOptions,
    ILogger<BrainRegulationConfigClient> logger) : IBrainRegulationConfigClient
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    public async Task<(bool Success, string? Error)> PushRegulationSnapshotAsync(
        string brainBaseUrl,
        RegulationSnapshotPayloadDto payload,
        CancellationToken cancellationToken = default)
    {
        var baseUrl = string.IsNullOrWhiteSpace(brainBaseUrl) ? brainOptions.Value.BaseUrl : brainBaseUrl;
        if (string.IsNullOrWhiteSpace(baseUrl))
        {
            return (false, "未配置 Brain BaseUrl");
        }

        var path = brainOptions.Value.ConfigApiPath.TrimEnd('/');
        var url = $"{baseUrl.TrimEnd('/')}{path}/regulation-snapshots";

        try
        {
            var client = httpClientFactory.CreateClient(nameof(BrainRegulationConfigClient));
            using var request = new HttpRequestMessage(HttpMethod.Put, url)
            {
                Content = JsonContent.Create(payload, options: JsonOptions),
            };

            if (!string.IsNullOrWhiteSpace(brainOptions.Value.ApiKey))
            {
                request.Headers.TryAddWithoutValidation("X-Api-Key", brainOptions.Value.ApiKey);
            }

            var response = await client.SendAsync(request, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync(cancellationToken);
                logger.LogWarning("Brain push failed Status={Status} Body={Body}", (int)response.StatusCode, body);
                return (false, $"Brain 返回 {(int)response.StatusCode}");
            }

            return (true, null);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Brain push exception SnapshotId={SnapshotId}", payload.SnapshotId);
            return (false, ex.Message);
        }
    }

    public async Task<(bool Success, string? Error)> PushLlmProfileAsync(
        LlmProfileBrainPushDto payload,
        CancellationToken cancellationToken = default)
    {
        var baseUrl = brainOptions.Value.BaseUrl;
        if (string.IsNullOrWhiteSpace(baseUrl))
        {
            return (false, "未配置 Brain BaseUrl（NXAI:Brain:BaseUrl）");
        }

        var path = brainOptions.Value.ConfigApiPath.TrimEnd('/');
        var url = $"{baseUrl.TrimEnd('/')}{path}/llm-profiles";

        try
        {
            var client = httpClientFactory.CreateClient(nameof(BrainRegulationConfigClient));
            using var request = new HttpRequestMessage(HttpMethod.Put, url)
            {
                Content = JsonContent.Create(payload, options: JsonOptions),
            };

            if (!string.IsNullOrWhiteSpace(brainOptions.Value.ApiKey))
            {
                request.Headers.TryAddWithoutValidation("X-Api-Key", brainOptions.Value.ApiKey);
            }

            var response = await client.SendAsync(request, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync(cancellationToken);
                logger.LogWarning("Brain llm-profile push failed Status={Status} Body={Body}", (int)response.StatusCode, body);
                return (false, $"Brain 返回 {(int)response.StatusCode}");
            }

            return (true, null);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Brain llm-profile push exception Code={Code}", payload.Code);
            return (false, ex.Message);
        }
    }

    public string ComputeChecksum(RegulationSnapshotPayloadDto payload)
    {
        var json = JsonSerializer.Serialize(payload, JsonOptions);
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(json));
        return $"sha256:{Convert.ToHexString(hash).ToLowerInvariant()}";
    }

}

internal sealed class TenantRegulationPublishOutboxWriter(
    ITenantRuntimeConfigRepository runtimeRepo,
    ITenantRegulationPublishOutboxRepository outboxRepo) : ITenantRegulationPublishOutboxWriter
{
    public async Task<long> EnqueueAsync(
        RegulationSnapshotPayloadDto payload,
        long templateId,
        CancellationToken cancellationToken = default)
    {
        var runtime = await runtimeRepo.GetCurrentAsync(cancellationToken)
                      ?? throw new InvalidOperationException("租户运行时未 Provision。");

        var now = DateTime.UtcNow;
        var entity = new TenantRegulationPublishOutbox
        {
            Id = IdGenerater.GetNextId(),
            CustomerId = runtime.CustomerId,
            TemplateId = templateId,
            SnapshotId = payload.SnapshotId,
            Version = payload.Version,
            ScopeType = payload.ScopeType,
            PayloadJson = JsonSerializer.Serialize(payload),
            Checksum = payload.Checksum,
            BrainBaseUrl = runtime.BrainBaseUrl,
            PushStatus = TenantRegulationPublishStatus.Pending,
            PublishedAt = payload.PublishedAt,
            CreateTime = now,
            ModifyTime = now,
        };

        await outboxRepo.InsertAsync(entity, cancellationToken);
        return entity.Id;
    }
}
