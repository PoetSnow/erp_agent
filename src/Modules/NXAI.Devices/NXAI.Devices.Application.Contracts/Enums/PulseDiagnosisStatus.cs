namespace NXAI.Devices.Application.Contracts.Enums;

/// <summary>
/// 脉诊业务状态（与 dx_pulse_diagnosis.status 一致）。
/// </summary>
public enum PulseDiagnosisStatus
{
    Draft = 0,
    Success = 2,
    Failed = 3,
    Recognizing = 101,
}
