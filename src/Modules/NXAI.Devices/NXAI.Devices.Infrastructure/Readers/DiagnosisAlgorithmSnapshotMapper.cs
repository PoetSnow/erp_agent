using NXAI.Devices.Domain.Models;
using NXAI.MasterData.Application.Contracts.Interfaces;
using MasterDataAlgorithmModality = NXAI.MasterData.Application.Contracts.Enums.AlgorithmModality;

namespace NXAI.Devices.Infrastructure.Readers;

/// <summary>
/// MasterData 算法配置 → Devices 域快照（Infrastructure 防腐映射，仅字段透传）。
/// </summary>
internal static class DiagnosisAlgorithmSnapshotMapper
{
    internal static async Task<DiagnosisAlgorithmSnapshot?> MapActiveAsync(
        IAlgorithmConfigService algorithmConfigService,
        long serviceRegionId,
        MasterDataAlgorithmModality modality,
        CancellationToken cancellationToken)
    {
        var config = await algorithmConfigService.GetActiveByRegionAndModalityAsync(serviceRegionId, modality);
        return config is null ? null : Map(config);
    }

    /// <summary>
    /// 将 MasterData 配置 DTO 映射为 Devices 域快照，不做厂商推断或凭证解析。
    /// </summary>
    internal static DiagnosisAlgorithmSnapshot Map(MasterData.Application.Contracts.Dtos.AlgorithmConfigDto config) =>
        new()
        {
            ConfigId = config.Id,
            ProviderId = config.AlgorithmProviderId,
            ProviderCode = config.ProviderCode,
            Modality = (int)config.Modality,
            Endpoint = config.Endpoint,
            ConfigJson = string.IsNullOrWhiteSpace(config.ConfigJson) ? "{}" : config.ConfigJson
        };
}
