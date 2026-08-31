using NXAI.Devices.Application.Contracts.Dtos;
using NXAI.Shared.Application.Contracts.Interfaces;

namespace NXAI.Devices.Application.Contracts.Interfaces;

/// <summary>
/// 读取设备 Legacy 调理解析上下文（跨模块只读）。
/// </summary>
public interface IDeviceRegulationContextReader : IAppService
{
    Task<DeviceRegulationContextDto?> GetAsync(long deviceId, CancellationToken cancellationToken = default);
}
