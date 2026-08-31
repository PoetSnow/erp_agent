using System.Text.Json.Serialization;

namespace NXAI.Integration.Application.Adapters.Common;

/// <summary>
/// 舌象检测匹配结果（算法 A，无检测时可能为空对象）
/// </summary>
public class ApiDetectMatches
{
    [JsonPropertyName("detect_boxes")]
    public List<ApiDetectBox>? DetectBoxes { get; set; }

    [JsonPropertyName("url")]
    public string? Url { get; set; }
}
