using NXAI.Customer.Application.Contracts.Interfaces;
using NXAI.Devices.Domain.Models;
using NXAI.Devices.Domain.Ports;
using NXAI.MasterData.Application.Contracts.Enums;

namespace NXAI.Devices.Infrastructure.Readers;

/// <summary>
/// 私有化租户：从 tn_algorithm_snapshot 读取（Provision 镜像，不查平台 MasterData）。
/// </summary>
internal sealed class TenantTongueDiagnosisAlgorithmReader(ITenantAlgorithmSnapshotReader tenantReader)
    : ITongueDiagnosisAlgorithmReader
{
    public async Task<DiagnosisAlgorithmSnapshot?> GetActiveByRegionAsync(
        long serviceRegionId,
        CancellationToken cancellationToken = default)
    {
        _ = serviceRegionId;
        var dto = await tenantReader.GetActiveByModalityAsync((int)AlgorithmModality.Tongue, cancellationToken);
        return dto is null ? null : Map(dto);
    }

    private static DiagnosisAlgorithmSnapshot Map(Customer.Application.Contracts.Dtos.TenantAlgorithmSnapshotDto dto) =>
        new()
        {
            ConfigId = dto.ConfigId,
            ProviderId = dto.ProviderId,
            ProviderCode = dto.ProviderCode,
            Modality = dto.Modality,
            Endpoint = dto.Endpoint,
            ConfigJson = dto.ConfigJson,
        };
}

internal sealed class TenantFaceDiagnosisAlgorithmReader(ITenantAlgorithmSnapshotReader tenantReader)
    : IFaceDiagnosisAlgorithmReader
{
    public Task<DiagnosisAlgorithmSnapshot?> GetActiveByRegionAsync(
        long serviceRegionId,
        CancellationToken cancellationToken = default)
    {
        _ = serviceRegionId;
        return MapAsync((int)AlgorithmModality.Face, cancellationToken);
    }

    private async Task<DiagnosisAlgorithmSnapshot?> MapAsync(int modality, CancellationToken cancellationToken)
    {
        var dto = await tenantReader.GetActiveByModalityAsync(modality, cancellationToken);
        return dto is null ? null : new DiagnosisAlgorithmSnapshot
        {
            ConfigId = dto.ConfigId,
            ProviderId = dto.ProviderId,
            ProviderCode = dto.ProviderCode,
            Modality = dto.Modality,
            Endpoint = dto.Endpoint,
            ConfigJson = dto.ConfigJson,
        };
    }
}

internal sealed class TenantPulseDiagnosisAlgorithmReader(ITenantAlgorithmSnapshotReader tenantReader)
    : IPulseDiagnosisAlgorithmReader
{
    public Task<DiagnosisAlgorithmSnapshot?> GetActiveByRegionAsync(
        long serviceRegionId,
        CancellationToken cancellationToken = default)
    {
        _ = serviceRegionId;
        return MapAsync((int)AlgorithmModality.Pulse, cancellationToken);
    }

    private async Task<DiagnosisAlgorithmSnapshot?> MapAsync(int modality, CancellationToken cancellationToken)
    {
        var dto = await tenantReader.GetActiveByModalityAsync(modality, cancellationToken);
        return dto is null ? null : new DiagnosisAlgorithmSnapshot
        {
            ConfigId = dto.ConfigId,
            ProviderId = dto.ProviderId,
            ProviderCode = dto.ProviderCode,
            Modality = dto.Modality,
            Endpoint = dto.Endpoint,
            ConfigJson = dto.ConfigJson,
        };
    }
}
