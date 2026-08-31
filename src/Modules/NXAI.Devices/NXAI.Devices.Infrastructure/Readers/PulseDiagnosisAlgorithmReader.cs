using NXAI.Devices.Domain.Models;
using NXAI.Devices.Domain.Ports;
using NXAI.MasterData.Application.Contracts.Enums;
using NXAI.MasterData.Application.Contracts.Interfaces;

namespace NXAI.Devices.Infrastructure.Readers;

/// <summary>
/// 脉诊算法读适配器：封装对 MasterData <see cref="IAlgorithmConfigService"/> 的访问。
/// </summary>
internal sealed class PulseDiagnosisAlgorithmReader(IAlgorithmConfigService algorithmConfigService)
    : IPulseDiagnosisAlgorithmReader
{
    /// <inheritdoc />
    public Task<DiagnosisAlgorithmSnapshot?> GetActiveByRegionAsync(
        long serviceRegionId,
        CancellationToken cancellationToken = default) =>
        DiagnosisAlgorithmSnapshotMapper.MapActiveAsync(
            algorithmConfigService,
            serviceRegionId,
            AlgorithmModality.Pulse,
            cancellationToken);
}
