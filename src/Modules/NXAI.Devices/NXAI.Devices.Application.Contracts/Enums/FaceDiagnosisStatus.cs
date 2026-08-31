namespace NXAI.Devices.Application.Contracts.Enums;

/// <summary>
/// 面诊业务状态（与 dx_face_diagnosis.status 一致）。
/// </summary>
public enum FaceDiagnosisStatus
{
    /// <summary>草稿：已落库，尚未发起厂商识别。</summary>
    Draft = 0,

    /// <summary>识别成功。</summary>
    Success = 2,

    /// <summary>识别失败。</summary>
    Failed = 3,

    /// <summary>识别中：已触发厂商首轮分析，等待回调/轮询。</summary>
    Recognizing = 101,
}
