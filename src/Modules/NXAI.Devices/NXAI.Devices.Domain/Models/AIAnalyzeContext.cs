namespace NXAI.Devices.Domain.Models;

/// <summary>
/// 投递 AI 域分析任务的统一上下文（舌/面/脉/穴位等模态共用）。
/// 模态差异仅体现在 <see cref="Content"/> JSON。
/// </summary>
public sealed class AIAnalyzeContext
{
    /// <summary>算法 Provider 编码（md_algorithm_provider.code）。</summary>
    public string AlgorithmCode { get; init; } = string.Empty;

    /// <summary>算法扩展配置 JSON（凭证、超时等）。</summary>
    public string AlgorithmJson { get; init; } = "{}";

    /// <summary>算法 Endpoint。</summary>
    public string ServiceUrl { get; init; } = string.Empty;

    /// <summary>诊测类型：tongue / face / pulse / acupoint 等。</summary>
    public string Type { get; init; } = string.Empty;

    /// <summary>各诊断主记录 Id（与 dx_diagnosis_route.id 一致）。</summary>
    public long DiagnosisId { get; init; }

    /// <summary>算法 Provider Id（快照）。</summary>
    public long ProviderId { get; init; }

    /// <summary>诊测模态（1 舌 / 2 面 / 3 脉）。</summary>
    public int Modality { get; init; }

    /// <summary>各模态业务请求体 JSON。</summary>
    public string Content { get; init; } = string.Empty;

    /// <summary>由算法快照与模态内容组装统一上下文。</summary>
    public static AIAnalyzeContext Create(
        DiagnosisAlgorithmSnapshot algorithm,
        string type,
        long diagnosisId,
        string content) =>
        new()
        {
            AlgorithmCode = algorithm.ProviderCode,
            AlgorithmJson = algorithm.ConfigJson,
            ServiceUrl = algorithm.Endpoint,
            ProviderId = algorithm.ProviderId,
            Modality = algorithm.Modality,
            Type = type,
            DiagnosisId = diagnosisId,
            Content = content
        };
}
