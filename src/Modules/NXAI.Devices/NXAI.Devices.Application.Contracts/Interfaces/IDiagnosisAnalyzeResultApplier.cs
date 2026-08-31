namespace NXAI.Devices.Application.Contracts.Interfaces;

using NXAI.Devices.Application.Contracts.Integration;
using NXAI.Shared.Application.Contracts.Interfaces;

/// <summary>
/// 将 HTTP/CAP 诊测结果写入 Device 域聚合（与 CAP Subscriber 语义一致）。
/// </summary>
public interface IDiagnosisAnalyzeResultApplier : IAppService
{
    Task ApplyCompletedAsync(DeviceAnalyzeCompletedMessage message, CancellationToken cancellationToken = default);

    Task ApplyFailedAsync(DeviceAnalyzeFailedMessage message, CancellationToken cancellationToken = default);
}
