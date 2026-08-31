namespace NXAI.Devices.Application.Contracts.Enums;

/// <summary>
/// 诊测会话状态。
/// </summary>
public enum DiagnosisSessionStatus
{
    Draft = 0,
    Waiting = 1,
    Processing = 2,
    Completed = 3,
    Failed = 4,
}
