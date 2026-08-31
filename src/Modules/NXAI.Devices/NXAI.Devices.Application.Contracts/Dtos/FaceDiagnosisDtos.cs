using NXAI.Shared.Application.Contracts.Dtos;

namespace NXAI.Devices.Application.Contracts.Dtos;

/// <summary>
/// 设备端创建面诊请求。
/// </summary>
public sealed class CreateFaceDiagnosisDto : InputDto
{
    /// <summary>就诊人 Id（dev_patient.id）。</summary>
    public long PatientId { get; set; }
   

    /// <summary>正面照 URL。</summary>
    public string ImageFront { get; set; } = string.Empty;

    /// <summary>左侧照 URL。</summary>
    public string ImageLeft { get; set; } = string.Empty;

    /// <summary>右侧照 URL。</summary>
    public string ImageRight { get; set; } = string.Empty;

    /// <summary>备注。</summary>
    public string? Remark { get; set; }
}

/// <summary>
/// 创建面诊响应。
/// </summary>
public sealed class CreateFaceDiagnosisResultDto
{
    /// <summary>面诊主记录 Id（dx_face_diagnosis.id）。</summary>
    public long FaceId { get; set; }

    /// <summary>当前状态，见 <see cref="Enums.FaceDiagnosisStatus"/>。</summary>
    public int Status { get; set; }

    /// <summary>提示信息。</summary>
    public string Message { get; set; } = string.Empty;
}
