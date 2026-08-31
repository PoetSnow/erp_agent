namespace NXAI.Integration.Application.Messages;

public sealed class DiagnosisAnalyzeRequested
{
    public string RequestId { get; set; } = string.Empty;
    public long SessionId { get; set; }
    public long DeviceId { get; set; }
    public string Modality { get; set; } = "tongue";
    public string Action { get; set; } = "analyze";
    public DiagnosisImageUrlsDto? Images { get; set; }
    public string? Gender { get; set; }
    public string? PulsePayload { get; set; }
    public AlgorithmSnapshotDto AlgorithmSnapshot { get; set; } = new();
    public DateTime PublishedAt { get; set; } = DateTime.UtcNow;
}

public sealed class DiagnosisImageUrlsDto
{
    public string? Front { get; set; }
    public string? Bottom { get; set; }
    public string? Left { get; set; }
    public string? Right { get; set; }
}
