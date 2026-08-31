using NXAI.Integration.Application.Messages;

namespace NXAI.Integration.Application.Messages;

public sealed class DiagnosisFaceAnswerRequested
{
    public string RequestId { get; set; } = string.Empty;
    public long SessionId { get; set; }
    public List<DiagnosisFaceAnswerItemDto> Answers { get; set; } = [];
    public AlgorithmSnapshotDto AlgorithmSnapshot { get; set; } = new();
    /// <summary>厂商首轮返回的 session_id（AL 等）。</summary>
    public string VendorSessionRef { get; set; } = string.Empty;
    public DateTime PublishedAt { get; set; } = DateTime.UtcNow;
}

public sealed class DiagnosisFaceAnswerItemDto
{
    public string SubjectId { get; set; } = string.Empty;
    public string? SubjectTitle { get; set; }
    public string? AnswerCode { get; set; }
    public string? AnswerText { get; set; }
}
