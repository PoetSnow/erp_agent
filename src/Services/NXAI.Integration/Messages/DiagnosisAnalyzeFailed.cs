namespace NXAI.Integration.Application.Messages;

public sealed class DiagnosisAnalyzeFailed
{
    public string RequestId { get; set; } = string.Empty;
    public long SessionId { get; set; }
    public string ErrorCode { get; set; } = string.Empty;
    public string ErrorMessage { get; set; } = string.Empty;
    public DateTime FailedAt { get; set; } = DateTime.UtcNow;
}
