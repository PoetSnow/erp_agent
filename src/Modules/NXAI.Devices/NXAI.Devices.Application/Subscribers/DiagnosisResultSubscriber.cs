using DotNetCore.CAP;
using Microsoft.Extensions.Logging;
using NXAI.Devices.Application.Contracts.Integration;
using NXAI.Devices.Application.Contracts.Interfaces;

namespace NXAI.Devices.Application.Subscribers;

/// <summary>
/// 消费 AI 诊测结果 CAP 消息（设备域自有模型），按路由 modality 写入舌/面/脉各自主表。
/// </summary>
public sealed class DiagnosisResultSubscriber(
    IDiagnosisAnalyzeResultApplier resultApplier,
    ILogger<DiagnosisResultSubscriber> logger) : ICapSubscribe
{
    [CapSubscribe(DeviceDiagnosisTopics.AnalyzeCompleted)]
    public Task HandleCompletedAsync(DeviceAnalyzeCompletedMessage message, CancellationToken cancellationToken = default)
    {
        logger.LogInformation(
            "Diagnosis completed SessionId={SessionId} Status={Status} RequestId={RequestId}",
            message.SessionId, message.Status, message.RequestId);
        return resultApplier.ApplyCompletedAsync(message, cancellationToken);
    }

    [CapSubscribe(DeviceDiagnosisTopics.AnalyzeFailed)]
    public Task HandleFailedAsync(DeviceAnalyzeFailedMessage message, CancellationToken cancellationToken = default)
    {
        logger.LogWarning(
            "Diagnosis failed SessionId={SessionId} Code={Code} Message={Message}",
            message.SessionId, message.ErrorCode, message.ErrorMessage);
        return resultApplier.ApplyFailedAsync(message, cancellationToken);
    }
}
