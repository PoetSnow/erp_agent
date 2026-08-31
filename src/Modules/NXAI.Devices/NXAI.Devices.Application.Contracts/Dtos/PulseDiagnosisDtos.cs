using NXAI.Shared.Application.Contracts.Dtos;

namespace NXAI.Devices.Application.Contracts.Dtos;

/// <summary>
/// 设备端创建脉诊请求。
/// </summary>
public sealed class CreatePulseDiagnosisDto : InputDto
{
    /// <summary>就诊人 Id（dev_patient.id）。</summary>
    public long PatientId { get; set; }

    /// <summary>诊断部位 Id。</summary>
    public long BodyPartId { get; set; }

    /// <summary>脉诊原始 JSON（设备采集）。</summary>
    public string PulsePayload { get; set; } = string.Empty;

    /// <summary>左手脉象 JSON（可选）。</summary>
    public string? PulseLeft { get; set; }

    /// <summary>右手脉象 JSON（可选）。</summary>
    public string? PulseRight { get; set; }

    /// <summary>备注。</summary>
    public string? Remark { get; set; }
}

/// <summary>
/// 创建脉诊响应。
/// </summary>
public sealed class CreatePulseDiagnosisResultDto
{
    public long PulseId { get; set; }
    public int Status { get; set; }
    public string Message { get; set; } = string.Empty;
}

/// <summary>
/// 脉诊会话查询响应（CAP 异步轮询）。
/// </summary>
public sealed class PulseDiagnosisSessionDto
{
    public long PulseId { get; set; }
    public int Status { get; set; }
    public string? ReportRawJson { get; set; }
}
