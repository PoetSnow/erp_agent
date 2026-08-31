using NXAI.Integration.Application.Models;

namespace NXAI.Integration.Application.Messages;

public sealed class DiagnosisAnalyzeCompleted
{
    public string RequestId { get; set; } = string.Empty;
    public long SessionId { get; set; }
    /// <summary>completed | pending | questions</summary>
    public string Status { get; set; } = "completed";
    public UnifiedHealthResponse? Unified { get; set; }
    public List<DiagnosisQuestionDto> Questions { get; set; } = [];
    public bool IsFinalResult { get; set; } = true;
    public string? VendorRef { get; set; }
    public DateTime CompletedAt { get; set; } = DateTime.UtcNow;
}

public sealed class DiagnosisQuestionDto
{
    public string SubjectId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public List<DiagnosisAnswerOptionDto> Options { get; set; } = [];
}

public sealed class DiagnosisAnswerOptionDto
{
    public string AnswerCode { get; set; } = string.Empty;
    public string AnswerText { get; set; } = string.Empty;
}
