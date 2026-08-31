namespace NXAI.Devices.Application.Contracts.Enums;

/// <summary>
/// 舌诊业务状态（与 dx_tongue_diagnosis.status 一致）。
/// </summary>
public enum TongueDiagnosisStatus
{
    Draft = 0,
    Success = 2,
    Failed = 3,
    Recognizing = 101,
}
