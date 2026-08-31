using System.Text.Json.Serialization;

namespace NXAI.Integration.Application.Adapters.Common;

/// <summary>
/// 穴位调理项（算法 B 通用）
/// </summary>
public class ApiAcupointItem
{
    [JsonPropertyName("acupointName")]
    public string? AcupointName { get; set; }

    [JsonPropertyName("acupointPic")]
    public string? AcupointPic { get; set; }

    [JsonPropertyName("moxibustionDuration")]
    public string? MoxibustionDuration { get; set; }
}
