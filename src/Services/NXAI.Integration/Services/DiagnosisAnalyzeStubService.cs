using NXAI.Integration.Application.Messages;
using NXAI.Integration.Application.Models;

namespace NXAI.Integration.Application.Services;

/// <summary>
/// 联调 Stub：固定分析结果，不调用厂商 HTTP。
/// </summary>
public sealed class DiagnosisAnalyzeStubService(ILogger<DiagnosisAnalyzeStubService> logger)
{
    public ModalityAnalyzeResult Analyze(DiagnosisAnalyzeRequested message)
    {
        var modality = message.Modality.Trim().ToLowerInvariant();
        logger.LogInformation(
            "Stub analyze (no vendor) SessionId={SessionId} Modality={Modality} RequestId={RequestId}",
            message.SessionId, modality, message.RequestId);

        return ModalityAnalyzeResult.Completed(
            BuildUnified(modality, message),
            vendorRef: $"stub-{modality}-{message.SessionId}",
            isFinal: true);
    }

    private static UnifiedHealthResponse BuildUnified(string modality, DiagnosisAnalyzeRequested message)
    {
        return new UnifiedHealthResponse
        {
            Meta = new UnifiedMeta
            {
                RecordId = message.SessionId.ToString(),
                Type = modality,
                Algorithm = message.AlgorithmSnapshot.ProviderCode,
                Success = true,
                Code = "STUB_OK",
                Message = "AI Integration stub result (no vendor call)",
                CreateTime = DateTime.UtcNow.ToString("O")
            },
            Summary = new UnifiedSummary
            {
                Result = "completed",
                MainConclusion = $"[{modality}] 联调 Stub 固定结论",
                MainOrgan = "stub",
                HealthScore = 88,
                RiskLevel = "low",
                Keywords = ["stub", modality]
            },
            Raw = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase)
            {
                ["stub"] = true,
                ["requestId"] = message.RequestId,
                ["sessionId"] = message.SessionId
            }
        };
    }
}
