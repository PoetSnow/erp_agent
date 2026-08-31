using System.Text.Json.Serialization;

namespace NXAI.Integration.Application.Adapters.Common;

/// <summary>
/// 饮食/用药建议（算法 B 通用）
/// </summary>
public class ApiDietSuggest
{
    [JsonPropertyName("food")]
    public string? Food { get; set; }

    [JsonPropertyName("foodBetter")]
    public string? FoodBetter { get; set; }

    [JsonPropertyName("foodWorse")]
    public string? FoodWorse { get; set; }

    [JsonPropertyName("medicine")]
    public string? Medicine { get; set; }
}
