using NXAI.Shared.Application.Contracts.Dtos;

namespace NXAI.Devices.Application.Contracts.Dtos;

/// <summary>
/// 设备端创建舌诊请求。
/// </summary>
public sealed class CreateTongueDiagnosisDto : InputDto
{
    /// <summary>就诊人 Id（dev_patient.id）。</summary>
    public long PatientId { get; set; }

    /// <summary>诊断部位 Id。</summary>
    public long BodyPartId { get; set; }

    /// <summary>舌面图 URL。</summary>
    public string ImageFront { get; set; } = string.Empty;

    /// <summary>舌底图 URL。</summary>
    public string ImageBottom { get; set; } = string.Empty;

    /// <summary>备注。</summary>
    public string? Remark { get; set; }
}

/// <summary>
/// 创建舌诊响应。
/// </summary>
public sealed class CreateTongueDiagnosisResultDto
{
    public long TongueId { get; set; }
    public int Status { get; set; }
    public string Message { get; set; } = string.Empty;
}
