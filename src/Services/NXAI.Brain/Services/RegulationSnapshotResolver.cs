using NXAI.Brain.Application.Aggregates;
using NXAI.Brain.Application.Constants;
using NXAI.Brain.Application.Contracts;
using NXAI.Brain.Application.Repositories;

namespace NXAI.Brain.Application.Services;

/// <summary>
/// 按 deviceId 解析生效调理快照（与 Central resolve 优先级一致；LLM 推理后续接入）。
/// </summary>
public sealed class RegulationSnapshotResolver(IConfigStoreRepository repository)
{
    public async Task<RegulationResolveResponseDto?> ResolveByDeviceIdAsync(
        long deviceId,
        CancellationToken cancellationToken = default)
    {
        var device = await repository.GetDeviceRegistryAsync(deviceId, cancellationToken);
        if (device is null)
        {
            return null;
        }

        if (!string.IsNullOrWhiteSpace(device.RegulationSnapshotRef))
        {
            var fixedSnapshot = await repository.GetSnapshotPayloadByIdAsync(device.RegulationSnapshotRef, cancellationToken);
            if (fixedSnapshot is not null)
            {
                return new RegulationResolveResponseDto
                {
                    DeviceId = deviceId,
                    SnapshotId = fixedSnapshot.SnapshotId,
                    Version = fixedSnapshot.Version,
                    ScopeType = fixedSnapshot.ScopeType,
                    TenantId = device.TenantId,
                    Snapshot = fixedSnapshot,
                };
            }
        }

        var tenantId = device.TenantId;
        var modelId = device.DeviceModelMaterialId;

        AiRegulationActiveIndex? activeIndex = null;
        int resolvedScope = RegulationScopeTypes.Global;

        if (device.LegacyCustomerId.HasValue)
        {
            activeIndex = await ResolveActiveIndexWithModelFallbackAsync(
                tenantId,
                RegulationScopeTypes.Customer,
                device.LegacyCustomerId,
                null,
                modelId,
                cancellationToken);
            resolvedScope = RegulationScopeTypes.Customer;
        }

        if (activeIndex is null && device.OwnerUserId.HasValue)
        {
            activeIndex = await ResolveActiveIndexWithModelFallbackAsync(
                tenantId,
                RegulationScopeTypes.Owner,
                null,
                device.OwnerUserId,
                modelId,
                cancellationToken);
            resolvedScope = RegulationScopeTypes.Owner;
        }

        activeIndex ??= await ResolveActiveIndexWithModelFallbackAsync(
            tenantId,
            RegulationScopeTypes.Global,
            null,
            null,
            modelId,
            cancellationToken);
        resolvedScope = activeIndex?.ScopeType ?? RegulationScopeTypes.Global;

        if (activeIndex is null)
        {
            return new RegulationResolveResponseDto
            {
                DeviceId = deviceId,
                TenantId = tenantId,
                ScopeType = resolvedScope,
            };
        }

        var snapshot = await repository.GetSnapshotPayloadByIdAsync(activeIndex.SnapshotId, cancellationToken);
        return new RegulationResolveResponseDto
        {
            DeviceId = deviceId,
            SnapshotId = activeIndex.SnapshotId,
            Version = activeIndex.Version,
            ScopeType = resolvedScope,
            TenantId = tenantId,
            Snapshot = snapshot,
        };
    }

    private async Task<AiRegulationActiveIndex?> ResolveActiveIndexWithModelFallbackAsync(
        string tenantId,
        int scopeType,
        long? legacyCustomerId,
        long? ownerUserId,
        long? deviceModelMaterialId,
        CancellationToken cancellationToken)
    {
        if (deviceModelMaterialId.HasValue)
        {
            var exact = await repository.FindActiveIndexAsync(
                tenantId,
                scopeType,
                legacyCustomerId,
                ownerUserId,
                deviceModelMaterialId,
                cancellationToken);
            if (exact is not null)
            {
                return exact;
            }
        }

        return await repository.FindActiveIndexAsync(
            tenantId,
            scopeType,
            legacyCustomerId,
            ownerUserId,
            null,
            cancellationToken);
    }
}
