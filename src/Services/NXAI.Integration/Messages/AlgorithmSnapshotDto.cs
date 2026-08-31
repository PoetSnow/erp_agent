namespace NXAI.Integration.Application.Messages;

/// <summary>
/// 会话级算法快照（Device 查库后写入 CAP 事件载荷）。
/// </summary>
public sealed class AlgorithmSnapshotDto
{
    public long ProviderId { get; set; }

    /// <summary>
    /// 算法 Provider 编码（md_algorithm_provider.code）。
    /// AI 侧按此字段路由厂商实现分支。
    /// </summary>
    public string ProviderCode { get; set; } = string.Empty;

    /// <summary>
    /// 诊测模态（AlgorithmModality：1 舌 / 2 面 / 3 脉）。
    /// </summary>
    public int Modality { get; set; }

    public string Endpoint { get; set; } = string.Empty;

    /// <summary>扩展配置 JSON（凭证、超时等）。</summary>
    public string ConfigJson { get; set; } = "{}";

    /// <summary>
    /// 已废弃：请使用 <see cref="ProviderCode"/>。
    /// </summary>
    [Obsolete("Use ProviderCode instead.")]
    public string VendorType
    {
        get => ProviderCode;
        set => ProviderCode = value;
    }

    /// <summary>
    /// 已废弃：凭证请从 <see cref="ConfigJson"/> 解析。
    /// </summary>
    [Obsolete("Parse credentials from ConfigJson in AI Integration.")]
    public AlgorithmCredentialsDto Credentials { get; set; } = new();
}

public sealed class AlgorithmCredentialsDto
{
    public string Key { get; set; } = string.Empty;
    public string Secret { get; set; } = string.Empty;
}
