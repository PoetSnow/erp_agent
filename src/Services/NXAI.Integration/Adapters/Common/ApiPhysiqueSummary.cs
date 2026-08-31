using System.Text.Json.Serialization;

namespace NXAI.Integration.Application.Adapters.Common;

/// <summary>
/// 体质/证候摘要（跨算法可映射的通用字段）
/// </summary>
public class ApiPhysiqueSummary
{
    [JsonPropertyName("physique_name")]
    public string? PhysiqueName { get; set; }

    [JsonPropertyName("physique_analysis")]
    public string? PhysiqueAnalysis { get; set; }

    [JsonPropertyName("typical_symptom")]
    public string? TypicalSymptom { get; set; }

    [JsonPropertyName("risk_warning")]
    public string? RiskWarning { get; set; }

    [JsonPropertyName("syndrome_uuid")]
    public string? SyndromeUuid { get; set; }

    [JsonPropertyName("syndrome_name")]
    public string? SyndromeName { get; set; }

    [JsonPropertyName("syndrome_introduction")]
    public string? SyndromeIntroduction { get; set; }
}
