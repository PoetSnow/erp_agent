using NXAI.Integration.Application.Messages;
using NXAI.Integration.Application.Models;

namespace NXAI.Integration.Application.Services;

/// <summary>
/// 模态分析结果（舌/面/脉 · CAP / HTTP 共用）。
/// </summary>
public sealed class ModalityAnalyzeResult
{
    public bool Success { get; init; }
    /// <summary>completed | questions | pending</summary>
    public string Status { get; init; } = "completed";
    public UnifiedHealthResponse? Unified { get; init; }
    public List<DiagnosisQuestionDto> Questions { get; init; } = [];
    public bool IsFinalResult { get; init; } = true;
    public string? VendorRef { get; init; }
    public string? VendorSessionRef { get; init; }
    public string? ErrorCode { get; init; }
    public string? ErrorMessage { get; init; }

    public static ModalityAnalyzeResult Completed(UnifiedHealthResponse unified, string? vendorRef, bool isFinal = true) => new()
    {
        Success = true,
        Status = "completed",
        Unified = unified,
        VendorRef = vendorRef,
        IsFinalResult = isFinal
    };

    public static ModalityAnalyzeResult AwaitingQuestions(
        List<DiagnosisQuestionDto> questions,
        string? vendorSessionRef,
        string? vendorRef) => new()
    {
        Success = true,
        Status = "questions",
        Questions = questions,
        VendorSessionRef = vendorSessionRef,
        VendorRef = vendorRef,
        IsFinalResult = false
    };

    public static ModalityAnalyzeResult Pending(string? vendorRef) => new()
    {
        Success = true,
        Status = "pending",
        VendorRef = vendorRef,
        IsFinalResult = false
    };

    public static ModalityAnalyzeResult Fail(string code, string message) => new()
    {
        Success = false,
        Status = "failed",
        ErrorCode = code,
        ErrorMessage = message
    };
}
