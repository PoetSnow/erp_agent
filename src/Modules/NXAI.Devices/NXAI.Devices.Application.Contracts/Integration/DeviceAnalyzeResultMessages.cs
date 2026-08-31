using System.Text.Json;

namespace NXAI.Devices.Application.Contracts.Integration;

/// <summary>
/// 设备域消费的 AI 分析完成消息（设备侧自有模型；报告 JSON 原样落库）。
/// </summary>
public sealed class DeviceAnalyzeCompletedMessage
{
    public string RequestId { get; set; } = string.Empty;
    public long SessionId { get; set; }
    /// <summary>completed | pending | questions</summary>
    public string Status { get; set; } = "completed";
    /// <summary>AI 报告 JSON，设备域不解析结构，直接存 reportrawjson。</summary>
    public JsonElement? Unified { get; set; }
    public List<DeviceFaceQuestionMessage> Questions { get; set; } = [];
    public bool IsFinalResult { get; set; } = true;
    public string? VendorRef { get; set; }
    public DateTime CompletedAt { get; set; } = DateTime.UtcNow;
}

public sealed class DeviceFaceQuestionMessage
{
    public string SubjectId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public List<DeviceFaceAnswerOptionMessage> Options { get; set; } = [];
}

public sealed class DeviceFaceAnswerOptionMessage
{
    public string AnswerCode { get; set; } = string.Empty;
    public string AnswerText { get; set; } = string.Empty;
}

/// <summary>
/// 设备域消费的 AI 分析失败消息。
/// </summary>
public sealed class DeviceAnalyzeFailedMessage
{
    public string RequestId { get; set; } = string.Empty;
    public long SessionId { get; set; }
    public string ErrorCode { get; set; } = string.Empty;
    public string ErrorMessage { get; set; } = string.Empty;
    public DateTime FailedAt { get; set; } = DateTime.UtcNow;
}
