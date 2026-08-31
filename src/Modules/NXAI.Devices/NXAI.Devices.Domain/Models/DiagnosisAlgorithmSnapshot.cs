namespace NXAI.Devices.Domain.Models;

/// <summary>
/// 诊测算法快照（Devices 域读模型，由 Infrastructure 从 MasterData 映射而来）。
/// </summary>
public sealed class DiagnosisAlgorithmSnapshot
{
    /// <summary>算法切换配置 Id（md_algorithm_config.id）。</summary>
    public long ConfigId { get; init; }

    /// <summary>算法 Provider Id。</summary>
    public long ProviderId { get; init; }

    /// <summary>
    /// Provider 编码（md_algorithm_provider.code 快照）。
    /// AI 侧按此字段路由到具体厂商实现。
    /// </summary>
    public string ProviderCode { get; init; } = string.Empty;

    /// <summary>诊测模态（AlgorithmModality：1 舌 / 2 面 / 3 脉）。</summary>
    public int Modality { get; init; }

    /// <summary>算法 Endpoint。</summary>
    public string Endpoint { get; init; } = string.Empty;

    /// <summary>扩展配置 JSON（凭证、超时等，由 AI 侧按需解析）。</summary>
    public string ConfigJson { get; init; } = "{}";
}
