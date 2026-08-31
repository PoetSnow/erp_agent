using System.Text.Json.Serialization;

namespace NXAI.Integration.Application.Adapters.Common;

/// <summary>
/// 面/舌特征项（算法 A 通用）
/// </summary>
public class ApiFeatureItem
{
    [JsonPropertyName("feature_category")]
    public string? FeatureCategory { get; set; }

    [JsonPropertyName("feature_group")]
    public string? FeatureGroup { get; set; }

    [JsonPropertyName("feature_name")]
    public string? FeatureName { get; set; }

    [JsonPropertyName("feature_situation")]
    public string? FeatureSituation { get; set; }

    [JsonPropertyName("feature_interpret")]
    public string? FeatureInterpret { get; set; }
}
