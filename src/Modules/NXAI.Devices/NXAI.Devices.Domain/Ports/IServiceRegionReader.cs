using NXAI.Devices.Domain.Models;

namespace NXAI.Devices.Domain.Ports;

/// <summary>
/// 服务区域主数据读 Port。
/// </summary>
public interface IServiceRegionReader
{
    Task<ServiceRegionBootstrap?> GetByIdAsync(long serviceRegionId, CancellationToken cancellationToken = default);

    Task<ServiceRegionBootstrap?> GetDefaultAsync(CancellationToken cancellationToken = default);
}
