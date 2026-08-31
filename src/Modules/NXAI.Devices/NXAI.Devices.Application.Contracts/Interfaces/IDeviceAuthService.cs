using NXAI.Devices.Application.Contracts.Dtos;
using NXAI.Shared.Application.Contracts.Interfaces;
using NXAI.Shared.Application.Contracts.ResultModels;

namespace NXAI.Devices.Application.Contracts.Interfaces;

/// <summary>
/// 设备认证服务：产品登录与档案查询。
/// </summary>
public interface IDeviceAuthService : IAppService
{
    Task<ServiceResult<DeviceAuthenticatedProductDto>> GetProductAsync(
        string androidDeviceSn,
        string pulseDeviceSn,
        CancellationToken cancellationToken = default);

    Task<DeviceProductResultDto?> GetProductByDeviceIdAsync(long deviceId, CancellationToken cancellationToken = default);
}
