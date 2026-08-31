namespace NXAI.Integration.Application.Messages;

/// <summary>
/// CAP Topic 常量（Device ↔ AI 诊测集成）。
/// </summary>
public static class DiagnosisTopics
{
    public const string AnalyzeRequested = "nxai.diagnosis.analyze.requested";
    public const string FaceAnswerRequested = "nxai.diagnosis.face.answer.requested";
    public const string AnalyzeCompleted = "nxai.diagnosis.analyze.completed";
    public const string AnalyzeFailed = "nxai.diagnosis.analyze.failed";
}
