using NXAI.Devices.Application.Contracts.Integration;
using NXAI.Devices.Domain.Models;

namespace NXAI.Devices.Domain.Ports;

/// <summary>
/// 诊测分析网关（DDD Port）：向 AI 域投递分析任务（CAP / HTTP 由 Infrastructure 实现）。
/// </summary>
public interface IDiagnosisAnalyzeGateway
{
    Task<DiagnosisAnalyzeGatewayResult> RequestAnalyzeAsync(
        AIAnalyzeContext context,
        CancellationToken cancellationToken = default);
}
