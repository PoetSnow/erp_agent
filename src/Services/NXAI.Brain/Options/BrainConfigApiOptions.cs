namespace NXAI.Brain.Application.Options;

/// <summary>Brain Config API 选项（appsettings: Brain:ConfigApi）。</summary>
public sealed class BrainConfigApiOptions
{
    public const string SectionName = "Brain:ConfigApi";

    /// <summary>可选；配置后要求请求头 X-Api-Key 匹配。</summary>
    public string ApiKey { get; set; } = string.Empty;
}
