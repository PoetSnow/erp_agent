using System.Text.Json.Serialization;

namespace NXAI.Integration.Application.Adapters.Common;

/// <summary>
/// 分类调理建议（面舌算法 A 通用结构）
/// </summary>
public class ApiAdviceCollection
{
    [JsonPropertyName("food")]
    public List<ApiAdviceItem>? Food { get; set; }

    [JsonPropertyName("music")]
    public List<ApiAdviceItem>? Music { get; set; }

    [JsonPropertyName("sleep")]
    public List<ApiAdviceItem>? Sleep { get; set; }

    [JsonPropertyName("sport")]
    public List<ApiAdviceItem>? Sport { get; set; }

    [JsonPropertyName("treatment")]
    public List<ApiAdviceItem>? Treatment { get; set; }
}
