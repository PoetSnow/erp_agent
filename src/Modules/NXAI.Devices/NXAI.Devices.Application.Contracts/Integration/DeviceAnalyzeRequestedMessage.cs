namespace NXAI.Devices.Application.Contracts.Integration;

/// <summary>
/// 设备域发布的 AI 分析请求（设备侧自有模型）。
/// </summary>
public sealed class DeviceAnalyzeRequestedMessage
{
    public string RequestId { get; set; } = string.Empty;
    public long SessionId { get; set; }
    public long DeviceId { get; set; }
    public string Modality { get; set; } = "tongue";
    public string Action { get; set; } = "analyze";
    public DeviceAnalyzeImageUrlsMessage? Images { get; set; }
    public string? Gender { get; set; }
    public string? PulsePayload { get; set; }
    public DeviceAlgorithmSnapshotMessage AlgorithmSnapshot { get; set; } = new();
    public DateTime PublishedAt { get; set; } = DateTime.UtcNow;
}

public sealed class DeviceAnalyzeImageUrlsMessage
{
    public string? Front { get; set; }
    public string? Bottom { get; set; }
    public string? Left { get; set; }
    public string? Right { get; set; }
}

public sealed class DeviceAlgorithmSnapshotMessage
{
    public long ProviderId { get; set; }
    public string ProviderCode { get; set; } = string.Empty;
    public int Modality { get; set; }
    public string Endpoint { get; set; } = string.Empty;
    public string ConfigJson { get; set; } = "{}";
}
