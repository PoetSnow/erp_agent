using NXAI.Devices.Domain.Models;

namespace NXAI.Devices.Domain.Ports;

/// <summary>
/// 舌诊算法读 Port（防腐 MasterData 算法配置）。
/// </summary>
public interface ITongueDiagnosisAlgorithmReader
{
    /// <summary>
    /// 按服务区域读取当前生效的舌诊算法快照。
    /// </summary>
    Task<DiagnosisAlgorithmSnapshot?> GetActiveByRegionAsync(
        long serviceRegionId,
        CancellationToken cancellationToken = default);
}
