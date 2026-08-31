using NXAI.SupplyChain.Domain.Models;

namespace NXAI.SupplyChain.Domain.Ports;

/// <summary>
/// 设备生命周期写 Port：销售出库后同步启用设备使用状态。
/// </summary>
public interface IDeviceLifecyclePort
{
    /// <summary>根据销售出库信息启用关联设备的使用状态。</summary>
    Task EnableUsageFromSalesOutboundAsync(
        SalesOutboundDeviceSyncCommand command,
        CancellationToken cancellationToken = default);
}
