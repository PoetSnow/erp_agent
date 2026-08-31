using NXAI.Shared.Application.Contracts.Dtos;

namespace NXAI.Devices.Application.Contracts.Dtos;

/// <summary>
/// 创建就诊人（patientId 由服务端生成，请求体无需传入）。
/// </summary>
public sealed class CreatePatientDto
{
    /// <summary>就诊人姓名。</summary>
    public string PatientName { get; set; } = string.Empty;

    /// <summary>性别。</summary>
    public string Gender { get; set; } = string.Empty;

    /// <summary>年龄。</summary>
    public int? Age { get; set; }

    /// <summary>设备 Id（可选；不传则使用当前 X-Device-Token 对应设备）。</summary>
    public long DeviceId { get; set; }
}

/// <summary>
/// 就诊人详情/列表项。
/// </summary>
public sealed class PatientDto
{
    /// <summary>就诊人 Id（字符串形式的雪花 Id）。</summary>
    public string PatientId { get; set; } = string.Empty;

    /// <summary>就诊人姓名。</summary>
    public string PatientName { get; set; } = string.Empty;

    /// <summary>性别。</summary>
    public string Gender { get; set; } = string.Empty;

    /// <summary>年龄。</summary>
    public int? Age { get; set; }
}

public sealed class SearchPatient : SearchPagedDto
{
    /// <summary>设备 Id（可选；不传则查当前 Token 设备）。</summary>
    public long DeviceId { get; set; }
}
