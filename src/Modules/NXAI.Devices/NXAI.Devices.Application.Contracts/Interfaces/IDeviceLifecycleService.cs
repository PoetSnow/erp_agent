using NXAI.Devices.Application.Contracts.Dtos;
using NXAI.Shared.Application.Contracts.Interfaces;
using NXAI.Shared.Application.Contracts.ResultModels;

namespace NXAI.Devices.Application.Contracts.Interfaces;

/// <summary>
/// 设备生命周期服务：生产入库注册与销售出库开通。
/// </summary>
public interface IDeviceLifecycleService : IAppService
{
    /// <summary>生产入库时注册单台设备档案。</summary>
    Task RegisterFromProductionInboundAsync(ProductionDeviceRegistrationDto input, CancellationToken cancellationToken = default);

    /// <summary>生产入库时批量注册设备档案。</summary>
    Task RegisterFromProductionInboundBatchAsync(IReadOnlyList<ProductionDeviceRegistrationDto> inputs, CancellationToken cancellationToken = default);

    /// <summary>销售出库时开通设备使用权限。</summary>
    Task EnableUsageFromSalesOutboundAsync(SalesOutboundDeviceSyncDto input, CancellationToken cancellationToken = default);

    /// <summary>绑定 Legacy B 端客户（历史过渡）。</summary>
    Task<ServiceResult> BindLegacyCustomerAsync(long deviceId, LegacyCustomerBindDto input, CancellationToken cancellationToken = default);
}
