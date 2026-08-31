namespace NXAI.Devices.Application.Contracts.Options;

/// <summary>
/// 诊测调用 AI 的传输方式（appsettings: NXAI:Diagnosis）。
/// </summary>
public enum DiagnosisTransportMode
{
    /// <summary>CAP 异步（平台 Central 默认同机房 RabbitMQ）。</summary>
    Cap = 0,

    /// <summary>HTTP 同步（私有化租户调平台 Integration/Brain）。</summary>
    Http = 1,
}

public sealed class DiagnosisTransportOptions
{
    public const string SectionName = "NXAI:Diagnosis";

    public DiagnosisTransportMode Transport { get; set; } = DiagnosisTransportMode.Cap;

    /// <summary>HTTP 模式下的 AI 根地址；空则读租户 tn_runtime_config.integrationbaseurl。</summary>
    public string IntegrationBaseUrl { get; set; } = string.Empty;

    public bool UseHttp => Transport == DiagnosisTransportMode.Http;
}
