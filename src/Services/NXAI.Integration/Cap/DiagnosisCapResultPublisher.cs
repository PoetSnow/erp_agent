using NXAI.Infra.EventBus;
using NXAI.Integration.Application.Messages;
using NXAI.Integration.Application.Messages;
using NXAI.Integration.Application.Services;

namespace NXAI.Integration.Application.Cap;

internal static class DiagnosisCapResultPublisher
{
    public static Task PublishAsync(
        IEventPublisher publisher,
        string requestId,
        long sessionId,
        ModalityAnalyzeResult result,
        CancellationToken cancellationToken)
    {
        if (!result.Success)
        {
            return publisher.PublishAsync(
                DiagnosisTopics.AnalyzeFailed,
                new DiagnosisAnalyzeFailed
                {
                    RequestId = requestId,
                    SessionId = sessionId,
                    ErrorCode = result.ErrorCode ?? "ANALYZE_FAILED",
                    ErrorMessage = result.ErrorMessage ?? "分析失败",
                    FailedAt = DateTime.UtcNow
                },
                cancellationToken: cancellationToken);
        }

        return publisher.PublishAsync(
            DiagnosisTopics.AnalyzeCompleted,
            new DiagnosisAnalyzeCompleted
            {
                RequestId = requestId,
                SessionId = sessionId,
                Status = result.Status,
                Unified = result.Unified,
                Questions = result.Questions,
                IsFinalResult = result.IsFinalResult,
                VendorRef = result.VendorRef ?? result.VendorSessionRef,
                CompletedAt = DateTime.UtcNow
            },
            cancellationToken: cancellationToken);
    }
}
