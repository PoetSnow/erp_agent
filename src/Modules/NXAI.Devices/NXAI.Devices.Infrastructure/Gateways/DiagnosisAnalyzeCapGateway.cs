using Microsoft.Extensions.Logging;
using NXAI.Devices.Application.Contracts.Integration;
using NXAI.Devices.Domain.Models;
using NXAI.Devices.Domain.Ports;
using DotNetCore.CAP;

namespace NXAI.Devices.Infrastructure.Gateways;

/// <summary>
/// 诊测分析网关：通过 CAP 发布设备域消息至 AI 集成服务。
/// </summary>
internal sealed class DiagnosisAnalyzeCapGateway(
    ICapPublisher capPublisher,
    ILogger<DiagnosisAnalyzeCapGateway> logger) : IDiagnosisAnalyzeGateway
{
    /// <inheritdoc />
    public async Task<DiagnosisAnalyzeGatewayResult> RequestAnalyzeAsync(
        AIAnalyzeContext context,
        CancellationToken cancellationToken = default)
    {
        var message = DiagnosisAnalyzeCapMapper.ToRequested(context);

        logger.LogInformation(
            "Publish diagnosis analyze requested: Topic={Topic} SessionId={SessionId} Modality={Modality} RequestId={RequestId} ProviderCode={ProviderCode}",
            DeviceDiagnosisTopics.AnalyzeRequested,
            message.SessionId,
            message.Modality,
            message.RequestId,
            message.AlgorithmSnapshot.ProviderCode);

        await capPublisher.PublishAsync(
            DeviceDiagnosisTopics.AnalyzeRequested,
            message,
            cancellationToken: cancellationToken);

        return DiagnosisAnalyzeGatewayResult.Deferred();
    }
}
