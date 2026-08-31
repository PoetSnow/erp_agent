using System.Text.Json;
using Microsoft.Extensions.Logging;
using NXAI.Brain.Application.Constants;
using NXAI.Brain.Application.Contracts;
using NXAI.Brain.Application.Repositories;

namespace NXAI.Brain.Application.Services;

/// <summary>
/// 接收调理方案快照：校验、幂等、事务写 Config Store。
/// </summary>
public sealed class RegulationSnapshotReceiveService(
    IConfigStoreRepository repository,
    ILogger<RegulationSnapshotReceiveService> logger)
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    public async Task<(ConfigReceiveResponseDto Response, int HttpStatus)> ReceiveAsync(
        RegulationSnapshotPayloadDto payload,
        string sourceHost,
        CancellationToken cancellationToken = default)
    {
        var validationError = ValidatePayload(payload);
        if (validationError is not null)
        {
            return (new ConfigReceiveResponseDto
            {
                Status = "rejected",
                Message = validationError,
            }, 400);
        }

        if (!RegulationSnapshotChecksum.Validate(payload))
        {
            return (new ConfigReceiveResponseDto
            {
                Status = "rejected",
                SnapshotId = payload.SnapshotId,
                Version = payload.Version,
                Message = "checksum 校验失败",
            }, 400);
        }

        var idempotencyKey = RegulationSnapshotChecksum.BuildIdempotencyKey(payload.SnapshotId, payload.Version);
        var existingReceipt = await repository.FindReceiptByIdempotencyKeyAsync(idempotencyKey, cancellationToken);
        if (existingReceipt is not null && existingReceipt.Status == ConfigPushReceiptStatus.Accepted)
        {
            logger.LogInformation(
                "Duplicate regulation snapshot SnapshotId={SnapshotId} Version={Version}",
                payload.SnapshotId,
                payload.Version);

            return (new ConfigReceiveResponseDto
            {
                Status = "duplicate",
                SnapshotId = payload.SnapshotId,
                Version = payload.Version,
                Message = "快照已接收",
            }, 200);
        }

        var payloadJson = JsonSerializer.Serialize(payload, JsonOptions);
        await repository.AcceptRegulationSnapshotAsync(payload, payloadJson, sourceHost, cancellationToken);

        logger.LogInformation(
            "Accepted regulation snapshot SnapshotId={SnapshotId} Version={Version} TenantId={TenantId} Scope={ScopeType}",
            payload.SnapshotId,
            payload.Version,
            payload.TenantId,
            payload.ScopeType);

        return (new ConfigReceiveResponseDto
        {
            Status = "accepted",
            SnapshotId = payload.SnapshotId,
            Version = payload.Version,
            Message = "快照已写入 Config Store",
        }, 201);
    }

    private static string? ValidatePayload(RegulationSnapshotPayloadDto payload)
    {
        if (string.IsNullOrWhiteSpace(payload.SnapshotId))
        {
            return "snapshotId 不能为空";
        }

        if (string.IsNullOrWhiteSpace(payload.Version))
        {
            return "version 不能为空";
        }

        if (string.IsNullOrWhiteSpace(payload.TenantId))
        {
            return "tenantId 不能为空";
        }

        if (payload.ScopeType is < RegulationScopeTypes.Global or > RegulationScopeTypes.Owner)
        {
            return "scopeType 无效";
        }

        if (payload.ScopeType == RegulationScopeTypes.Customer && !payload.LegacyCustomerId.HasValue)
        {
            return "Customer scope 必须提供 legacyCustomerId";
        }

        if (payload.ScopeType == RegulationScopeTypes.Owner && !payload.OwnerUserId.HasValue)
        {
            return "Owner scope 必须提供 ownerUserId";
        }

        if (payload.SchemaVersion < 2)
        {
            return "仅支持 schemaVersion=2 调理策略快照";
        }

        if (payload.Strategy is null || payload.Strategy.Id <= 0)
        {
            return "strategy.id 无效";
        }

        return null;
    }
}
