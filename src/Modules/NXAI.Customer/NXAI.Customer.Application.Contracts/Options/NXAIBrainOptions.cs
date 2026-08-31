namespace NXAI.Customer.Application.Contracts.Options;

/// <summary>
/// AI 大脑 Config API（appsettings: NXAI:Brain）。
/// </summary>
public sealed class NXAIBrainOptions
{
    public const string SectionName = "NXAI:Brain";

    /// <summary>Brain API 根地址（平台 Central 发布快照用）。</summary>
    public string BaseUrl { get; set; } = string.Empty;

    /// <summary>Config API 路径前缀。</summary>
    public string ConfigApiPath { get; set; } = "/api/ai/config";

    /// <summary>内部 API Key（可选）。</summary>
    public string ApiKey { get; set; } = string.Empty;
}
