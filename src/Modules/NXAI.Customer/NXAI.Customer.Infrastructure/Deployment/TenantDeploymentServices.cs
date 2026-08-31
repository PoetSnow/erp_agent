using NXAI.Customer.Application.Contracts.Interfaces;
using NXAI.Customer.Domain.Aggregates.Tenant;
using NXAI.Customer.Domain.Repositories;

namespace NXAI.Customer.Infrastructure.Deployment;

/// <summary>
/// 平台 Central：customerId 由 Console 选择，校验 md_customer 存在。
/// </summary>
internal sealed class PlatformRegulationCustomerContext(ICustomerRepository customerRepo) : IRegulationCustomerContext
{
    public long? FixedCustomerId => null;

    public Task<bool> ExistsAsync(long customerId, CancellationToken cancellationToken = default) =>
        customerRepo.ExistsAsync(customerId, cancellationToken);

    public Task<long?> ResolveCustomerIdForScopeAsync(
        Application.Contracts.Enums.RegulationTemplateScopeType scopeType,
        long? requestedCustomerId,
        CancellationToken cancellationToken = default)
    {
        if (scopeType == Application.Contracts.Enums.RegulationTemplateScopeType.Global)
        {
            return Task.FromResult<long?>(null);
        }

        return Task.FromResult(requestedCustomerId);
    }
}

/// <summary>
/// 私有化租户：customerId 固定为 tn_runtime_config.customerid。
/// </summary>
internal sealed class TenantRegulationCustomerContext(
    ITenantRuntimeConfigRepository runtimeRepo) : IRegulationCustomerContext
{
    public long? FixedCustomerId => _cached?.CustomerId;

    private TenantRuntimeConfig? _cached;

    public async Task<bool> ExistsAsync(long customerId, CancellationToken cancellationToken = default)
    {
        var runtime = await GetRuntimeAsync(cancellationToken);
        return runtime is not null && runtime.CustomerId == customerId;
    }

    public async Task<long?> ResolveCustomerIdForScopeAsync(
        Application.Contracts.Enums.RegulationTemplateScopeType scopeType,
        long? requestedCustomerId,
        CancellationToken cancellationToken = default)
    {
        if (scopeType == Application.Contracts.Enums.RegulationTemplateScopeType.Global)
        {
            return null;
        }

        var runtime = await GetRuntimeAsync(cancellationToken);
        return runtime?.CustomerId;
    }

    private async Task<TenantRuntimeConfig?> GetRuntimeAsync(CancellationToken cancellationToken)
    {
        _cached ??= await runtimeRepo.GetCurrentAsync(cancellationToken);
        return _cached;
    }
}

/// <summary>
/// 私有化租户运行时锚点。
/// </summary>
internal sealed class TenantRuntimeContext(ITenantRuntimeConfigRepository runtimeRepo) : ITenantRuntimeContext
{
    private Domain.Aggregates.Tenant.TenantRuntimeConfig? _cached;

    public long CustomerId => Get().CustomerId;

    public string TenantCode => Get().TenantCode;

    public string BrainBaseUrl => Get().BrainBaseUrl;

    public string IntegrationBaseUrl => Get().IntegrationBaseUrl;

    public string ApiBaseUrl => Get().ApiBaseUrl;

    public bool IsConfigured => _cached is not null || TryLoad();

    private Domain.Aggregates.Tenant.TenantRuntimeConfig Get()
    {
        if (_cached is null && !TryLoad())
        {
            throw new InvalidOperationException("租户运行时未 Provision，请先写入 tn_runtime_config。");
        }

        return _cached!;
    }

    private bool TryLoad()
    {
        _cached = runtimeRepo.GetCurrentAsync().GetAwaiter().GetResult();
        return _cached is not null;
    }
}

/// <summary>
/// 平台模式下占位（不应被调用）。
/// </summary>
internal sealed class NullTenantRuntimeContext : ITenantRuntimeContext
{
    public long CustomerId => throw new InvalidOperationException("当前 Host 非私有化租户模式。");
    public string TenantCode => string.Empty;
    public string BrainBaseUrl => string.Empty;
    public string IntegrationBaseUrl => string.Empty;
    public string ApiBaseUrl => string.Empty;
    public bool IsConfigured => false;
}

internal sealed class TenantAlgorithmSnapshotReader(
    ITenantRuntimeConfigRepository runtimeRepo,
    ITenantAlgorithmSnapshotRepository snapshotRepo) : ITenantAlgorithmSnapshotReader
{
    public async Task<Application.Contracts.Dtos.TenantAlgorithmSnapshotDto?> GetActiveByModalityAsync(
        int modality,
        CancellationToken cancellationToken = default)
    {
        var runtime = await runtimeRepo.GetCurrentAsync(cancellationToken);
        if (runtime is null)
        {
            return null;
        }

        var snapshot = await snapshotRepo.GetActiveByModalityAsync(runtime.CustomerId, modality, cancellationToken);
        return snapshot is null ? null : Map(snapshot);
    }

    private static Application.Contracts.Dtos.TenantAlgorithmSnapshotDto Map(
        Domain.Aggregates.Tenant.TenantAlgorithmSnapshot snapshot) =>
        new()
        {
            ConfigId = snapshot.ConfigId,
            ProviderId = snapshot.ProviderId,
            ProviderCode = snapshot.ProviderCode,
            Modality = snapshot.Modality,
            Endpoint = snapshot.Endpoint,
            ConfigJson = string.IsNullOrWhiteSpace(snapshot.ConfigJson) ? "{}" : snapshot.ConfigJson,
        };
}
