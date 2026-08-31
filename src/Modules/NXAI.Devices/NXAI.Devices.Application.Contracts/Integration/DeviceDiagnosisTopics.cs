namespace NXAI.Devices.Application.Contracts.Integration;

/// <summary>
/// 设备域 CAP Topic（与 AI 集成服务约定 JSON 字段一致，开发时自行对齐）。
/// </summary>
public static class DeviceDiagnosisTopics
{
    public const string AnalyzeRequested = "nxai.diagnosis.analyze.requested";
    public const string FaceAnswerRequested = "nxai.diagnosis.face.answer.requested";
    public const string AnalyzeCompleted = "nxai.diagnosis.analyze.completed";
    public const string AnalyzeFailed = "nxai.diagnosis.analyze.failed";
}
