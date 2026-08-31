using DotNetCore.CAP;
using Microsoft.Extensions.Options;
using NXAI.Integration.Application.Options;
using NXAI.Integration.Application.Services;
using NXAI.Infra.EventBus;
using NXAI.Integration.Application.Messages;
using NXAI.Integration.Application.Messages;

namespace NXAI.Integration.Application.Cap;

/// <summary>
/// CAP：消费舌/面/脉首轮分析请求。
/// </summary>
public sealed class DiagnosisAnalyzeRequestedHandler(
    IOptions<AiIntegrationDiagnosisOptions> diagnosisOptions,
    DiagnosisAnalyzeStubService stubService,
    TongueAnalyzeService tongueAnalyzeService,
    FaceAnalyzeService faceAnalyzeService,
    PulseAnalyzeService pulseAnalyzeService,
    IEventPublisher eventPublisher,
    ILogger<DiagnosisAnalyzeRequestedHandler> logger) : ICapSubscribe
{
    [CapSubscribe(DiagnosisTopics.AnalyzeRequested)]
    public async Task HandleAsync(DiagnosisAnalyzeRequested message, CancellationToken cancellationToken = default)
    {
        logger.LogInformation(
            "CAP analyze SessionId={SessionId} Modality={Modality} RequestId={RequestId}",
            message.SessionId, message.Modality, message.RequestId);

        var result = await AnalyzeAsync(message, cancellationToken);
        await DiagnosisCapResultPublisher.PublishAsync(
            eventPublisher, message.RequestId, message.SessionId, result, cancellationToken);
    }

    internal Task<ModalityAnalyzeResult> AnalyzeAsync(
        DiagnosisAnalyzeRequested message,
        CancellationToken cancellationToken)
    {
        if (diagnosisOptions.Value.UseStubVendor)
        {
            return Task.FromResult(stubService.Analyze(message));
        }

        var modality = message.Modality.Trim().ToLowerInvariant();
        return modality switch
        {
            "tongue" => tongueAnalyzeService.AnalyzeAsync(message, cancellationToken),
            "face" => faceAnalyzeService.AnalyzeFirstRoundAsync(message, cancellationToken),
            "pulse" => pulseAnalyzeService.AnalyzeAsync(message, cancellationToken),
            _ => Task.FromResult(ModalityAnalyzeResult.Fail("UNSUPPORTED_MODALITY", $"不支持的 modality={message.Modality}"))
        };
    }
}
