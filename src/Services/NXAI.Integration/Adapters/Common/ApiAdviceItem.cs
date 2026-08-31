using System.Text.Json.Serialization;

namespace NXAI.Integration.Application.Adapters.Common;

/// <summary>
/// 调理建议项（饮食/音乐/睡眠/运动/治疗等分类下的单条建议）
/// </summary>
public class ApiAdviceItem
{
    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [JsonPropertyName("advice")]
    public string? Advice { get; set; }
}
