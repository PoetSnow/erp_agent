using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using NXAI.Brain.Application.Aggregates;
using NXAI.Brain.Application.Constants;
using NXAI.Brain.Application.Contracts;
using NXAI.Brain.Application.Persistence;
using NXAI.Brain.Application.Services;
using NXAI.Infra.IdGenerater.Yitter;

namespace NXAI.Brain.Application.Repositories;

internal sealed class ConfigStoreRepository(BrainDbContext db) : IConfigStoreRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    public Task<AiConfigPushReceipt?> FindReceiptByIdempotencyKeyAsync(
        string idempotencyKey,
        CancellationToken cancellationToken = default) =>
        db.Set<AiConfigPushReceipt>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.IdempotencyKey == idempotencyKey, cancellationToken);

    public Task<AiRegulationSnapshot?> FindSnapshotBySnapshotIdAsync(
        string snapshotId,
        CancellationToken cancellationToken = default) =>
        db.Set<AiRegulationSnapshot>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.SnapshotId == snapshotId, cancellationToken);

    public async Task<AiRegulationActiveIndex?> FindActiveIndexAsync(
        string tenantId,
        int scopeType,
        long? legacyCustomerId,
        long? ownerUserId,
        long? deviceModelMaterialId,
        CancellationToken cancellationToken = default)
    {
        var query = db.Set<AiRegulationActiveIndex>()
            .AsNoTracking()
            .Where(x => x.TenantId == tenantId && x.ScopeType == scopeType);

        query = legacyCustomerId.HasValue
            ? query.Where(x => x.LegacyCustomerId == legacyCustomerId)
            : query.Where(x => x.LegacyCustomerId == null);

        query = ownerUserId.HasValue
            ? query.Where(x => x.OwnerUserId == ownerUserId)
            : query.Where(x => x.OwnerUserId == null);

        query = deviceModelMaterialId.HasValue
            ? query.Where(x => x.DeviceModelMaterialId == deviceModelMaterialId)
            : query.Where(x => x.DeviceModelMaterialId == null);

        return await query.FirstOrDefaultAsync(cancellationToken);
    }

    public async Task AcceptRegulationSnapshotAsync(
        RegulationSnapshotPayloadDto payload,
        string payloadJson,
        string sourceHost,
        CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var idempotencyKey = BuildSnapshotIdempotencyKey(payload.SnapshotId, payload.Version);

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        var snapshotEntity = new AiRegulationSnapshot
        {
            Id = IdGenerater.GetNextId(),
            SnapshotId = payload.SnapshotId,
            Version = payload.Version,
            TenantId = payload.TenantId,
            TenantCode = payload.TenantCode,
            ScopeType = payload.ScopeType,
            LegacyCustomerId = payload.LegacyCustomerId,
            OwnerUserId = payload.OwnerUserId,
            DeviceModelMaterialId = payload.DeviceModelMaterialId,
            TemplateId = payload.Strategy?.Id ?? 0,
            TemplateCode = payload.Strategy?.Code ?? string.Empty,
            TemplateName = payload.Strategy?.Name ?? string.Empty,
            PayloadJson = payloadJson,
            Checksum = payload.Checksum,
            PublishedAt = payload.PublishedAt,
            SourceHost = sourceHost,
            IsActive = true,
            CreateTime = now,
        };
        db.Set<AiRegulationSnapshot>().Add(snapshotEntity);

        await DeactivateSupersededSnapshotsAsync(payload, cancellationToken);

        var activeIndex = await db.Set<AiRegulationActiveIndex>()
            .FirstOrDefaultAsync(x =>
                x.TenantId == payload.TenantId
                && x.ScopeType == payload.ScopeType
                && x.LegacyCustomerId == payload.LegacyCustomerId
                && x.OwnerUserId == payload.OwnerUserId
                && x.DeviceModelMaterialId == payload.DeviceModelMaterialId,
                cancellationToken);

        if (activeIndex is null)
        {
            db.Set<AiRegulationActiveIndex>().Add(new AiRegulationActiveIndex
            {
                Id = IdGenerater.GetNextId(),
                TenantId = payload.TenantId,
                ScopeType = payload.ScopeType,
                LegacyCustomerId = payload.LegacyCustomerId,
                OwnerUserId = payload.OwnerUserId,
                DeviceModelMaterialId = payload.DeviceModelMaterialId,
                SnapshotId = payload.SnapshotId,
                Version = payload.Version,
                ActivatedAt = payload.PublishedAt,
                CreateTime = now,
                ModifyTime = now,
            });
        }
        else
        {
            activeIndex.SnapshotId = payload.SnapshotId;
            activeIndex.Version = payload.Version;
            activeIndex.ActivatedAt = payload.PublishedAt;
            activeIndex.ModifyTime = now;
            db.Set<AiRegulationActiveIndex>().Update(activeIndex);
        }

        db.Set<AiConfigPushReceipt>().Add(new AiConfigPushReceipt
        {
            Id = IdGenerater.GetNextId(),
            ReceiptType = ConfigPushReceiptTypes.RegulationSnapshot,
            SnapshotId = payload.SnapshotId,
            Version = payload.Version,
            TenantId = payload.TenantId,
            LegacyCustomerId = payload.LegacyCustomerId,
            SourceHost = sourceHost,
            IdempotencyKey = idempotencyKey,
            HttpStatus = 201,
            Status = ConfigPushReceiptStatus.Accepted,
            ReceivedAt = now,
        });

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    public async Task UpsertDeviceRegistryAsync(
        DeviceRegistryUpsertDto input,
        string sourceHost,
        CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var idempotencyKey = $"device:{input.DeviceId}:{now:yyyyMMddHHmmss}";

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        var existing = await db.Set<AiDeviceRegistry>()
            .FirstOrDefaultAsync(x => x.DeviceId == input.DeviceId, cancellationToken);

        if (existing is null)
        {
            db.Set<AiDeviceRegistry>().Add(new AiDeviceRegistry
            {
                DeviceId = input.DeviceId,
                TenantId = input.TenantId,
                TenantCode = input.TenantCode,
                LegacyCustomerId = input.LegacyCustomerId,
                OwnerUserId = input.OwnerUserId,
                DeviceModelMaterialId = input.DeviceModelMaterialId,
                ServiceRegionId = input.ServiceRegionId,
                TenantApiBaseUrl = input.TenantApiBaseUrl,
                LlmProfileCode = input.LlmProfileCode,
                RegulationSnapshotRef = input.RegulationSnapshotRef,
                Status = input.Status,
                RegisteredAt = now,
                LastSyncedAt = now,
                PayloadJson = input.PayloadJson,
                CreateTime = now,
                ModifyTime = now,
            });
        }
        else
        {
            existing.TenantId = input.TenantId;
            existing.TenantCode = input.TenantCode;
            existing.LegacyCustomerId = input.LegacyCustomerId;
            existing.OwnerUserId = input.OwnerUserId;
            existing.DeviceModelMaterialId = input.DeviceModelMaterialId;
            existing.ServiceRegionId = input.ServiceRegionId;
            existing.TenantApiBaseUrl = input.TenantApiBaseUrl;
            existing.LlmProfileCode = input.LlmProfileCode;
            existing.RegulationSnapshotRef = input.RegulationSnapshotRef;
            existing.Status = input.Status;
            existing.LastSyncedAt = now;
            existing.PayloadJson = input.PayloadJson;
            existing.ModifyTime = now;
            db.Set<AiDeviceRegistry>().Update(existing);
        }

        db.Set<AiConfigPushReceipt>().Add(new AiConfigPushReceipt
        {
            Id = IdGenerater.GetNextId(),
            ReceiptType = ConfigPushReceiptTypes.DeviceRegistry,
            SnapshotId = input.DeviceId.ToString(),
            Version = string.Empty,
            TenantId = input.TenantId,
            LegacyCustomerId = input.LegacyCustomerId,
            SourceHost = sourceHost,
            IdempotencyKey = idempotencyKey,
            HttpStatus = 200,
            Status = ConfigPushReceiptStatus.Accepted,
            ReceivedAt = now,
        });

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    public async Task UpsertLlmProfileAsync(
        LlmProfileUpsertDto input,
        string sourceHost,
        CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var code = input.Code.Trim();
        var idempotencyKey = $"llm-profile:{code}:{input.Id}";

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        if (input.IsDefault)
        {
            var defaults = await db.Set<AiLlmProfile>().Where(x => x.IsDefault).ToListAsync(cancellationToken);
            foreach (var item in defaults)
            {
                item.IsDefault = false;
                item.ModifyTime = now;
            }
        }

        var existing = await db.Set<AiLlmProfile>().FirstOrDefaultAsync(x => x.Code == code, cancellationToken);
        if (existing is null)
        {
            db.Set<AiLlmProfile>().Add(new AiLlmProfile
            {
                Id = input.Id > 0 ? input.Id : IdGenerater.GetNextId(),
                Code = code,
                Name = input.Name.Trim(),
                ProviderCode = input.ProviderCode?.Trim() ?? string.Empty,
                ModelName = input.ModelName?.Trim() ?? string.Empty,
                Endpoint = input.Endpoint?.Trim() ?? string.Empty,
                ConfigJson = string.IsNullOrWhiteSpace(input.ConfigJson) ? "{}" : input.ConfigJson,
                SecretRef = input.SecretRef?.Trim() ?? string.Empty,
                Status = input.Enabled ? 1 : 2,
                IsDefault = input.IsDefault,
                Remark = input.Remark?.Trim() ?? string.Empty,
                CreateTime = now,
                ModifyTime = now,
            });
        }
        else
        {
            existing.Name = input.Name.Trim();
            existing.ProviderCode = input.ProviderCode?.Trim() ?? string.Empty;
            existing.ModelName = input.ModelName?.Trim() ?? string.Empty;
            existing.Endpoint = input.Endpoint?.Trim() ?? string.Empty;
            existing.ConfigJson = string.IsNullOrWhiteSpace(input.ConfigJson) ? "{}" : input.ConfigJson;
            existing.SecretRef = input.SecretRef?.Trim() ?? string.Empty;
            existing.Status = input.Enabled ? 1 : 2;
            existing.IsDefault = input.IsDefault;
            existing.Remark = input.Remark?.Trim() ?? string.Empty;
            existing.ModifyTime = now;
            db.Set<AiLlmProfile>().Update(existing);
        }

        db.Set<AiConfigPushReceipt>().Add(new AiConfigPushReceipt
        {
            Id = IdGenerater.GetNextId(),
            ReceiptType = ConfigPushReceiptTypes.LlmProfile,
            SnapshotId = code,
            Version = input.Id.ToString(),
            TenantId = "central",
            SourceHost = sourceHost,
            IdempotencyKey = $"{idempotencyKey}:{now:yyyyMMddHHmmss}",
            HttpStatus = 200,
            Status = ConfigPushReceiptStatus.Accepted,
            ReceivedAt = now,
        });

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    public Task<AiDeviceRegistry?> GetDeviceRegistryAsync(long deviceId, CancellationToken cancellationToken = default) =>
        db.Set<AiDeviceRegistry>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.DeviceId == deviceId && x.Status == 1, cancellationToken);

    public async Task<RegulationSnapshotPayloadDto?> GetSnapshotPayloadByIdAsync(
        string snapshotId,
        CancellationToken cancellationToken = default)
    {
        var entity = await db.Set<AiRegulationSnapshot>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.SnapshotId == snapshotId && x.IsActive, cancellationToken);

        if (entity is null || string.IsNullOrWhiteSpace(entity.PayloadJson))
        {
            return null;
        }

        return JsonSerializer.Deserialize<RegulationSnapshotPayloadDto>(entity.PayloadJson, JsonOptions);
    }

    private async Task DeactivateSupersededSnapshotsAsync(
        RegulationSnapshotPayloadDto payload,
        CancellationToken cancellationToken)
    {
        var previousActive = await db.Set<AiRegulationSnapshot>()
            .Where(x => x.TenantId == payload.TenantId
                        && x.ScopeType == payload.ScopeType
                        && x.LegacyCustomerId == payload.LegacyCustomerId
                        && x.OwnerUserId == payload.OwnerUserId
                        && x.DeviceModelMaterialId == payload.DeviceModelMaterialId
                        && x.IsActive
                        && x.SnapshotId != payload.SnapshotId)
            .ToListAsync(cancellationToken);

        foreach (var item in previousActive)
        {
            item.IsActive = false;
            item.SupersededBy = payload.SnapshotId;
            db.Set<AiRegulationSnapshot>().Update(item);
        }
    }

    internal static string BuildSnapshotIdempotencyKey(string snapshotId, string version) =>
        RegulationSnapshotChecksum.BuildIdempotencyKey(snapshotId, version);
}
