namespace NXAI.Integration.Application.Options;

/// <summary>
/// AI 诊测联调配置（appsettings: AiIntegration:Diagnosis）。
/// </summary>
public sealed class AiIntegrationDiagnosisOptions
{
    public const string SectionName = "AiIntegration:Diagnosis";

    /// <summary>
    /// true：不请求第三方厂商，CAP 消费后直接发布固定 completed 结果（联调 Device ↔ AI 链路）。
    /// </summary>
    public bool UseStubVendor { get; set; }
}
