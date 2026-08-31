using DotNetCore.CAP;
using NXAI.Integration.Application.Services;
using NXAI.Infra.EventBus;
using NXAI.Integration.Application.Messages;

namespace NXAI.Integration.Application.Cap;

/// <summary>
/// CAP：面诊答题终轮。
/// </summary>
public sealed class DiagnosisFaceAnswerRequestedHandler(
    FaceAnalyzeService faceAnalyzeService,
    IEventPublisher eventPublisher,
    ILogger<DiagnosisFaceAnswerRequestedHandler> logger) : ICapSubscribe
{
    [CapSubscribe(DiagnosisTopics.FaceAnswerRequested)]
    public async Task HandleAsync(DiagnosisFaceAnswerRequested message, CancellationToken cancellationToken = default)
    {
        logger.LogInformation(
            "CAP face answer SessionId={SessionId} RequestId={RequestId}",
            message.SessionId, message.RequestId);

        var result = await faceAnalyzeService.SubmitAnswersAsync(message, cancellationToken);
        await DiagnosisCapResultPublisher.PublishAsync(
            eventPublisher, message.RequestId, message.SessionId, result, cancellationToken);
    }
}
