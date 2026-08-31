using NXAI.Integration.Application.Messages;
using NXAI.Integration.Application.Models;

namespace NXAI.Integration.Application.Contracts;

/// <summary>
/// HTTP 同步推理响应包络（与 CAP Completed 字段对齐）。
/// </summary>
public sealed class DiagnosisAnalyzeHttpResponse
{
    public string RequestId { get; set; } = string.Empty;
    public long SessionId { get; set; }
    /// <summary>completed | questions | pending | failed</summary>
    public string Status { get; set; } = "completed";
    public UnifiedHealthResponse? Unified { get; set; }
    public List<DiagnosisQuestionDto> Questions { get; set; } = [];
    public bool IsFinalResult { get; set; } = true;
    public string? VendorRef { get; set; }
    public DiagnosisAnalyzeHttpError? Error { get; set; }
}

public sealed class DiagnosisAnalyzeHttpError
{
    public string Code { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}
