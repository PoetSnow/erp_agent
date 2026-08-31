using System.Text.Json.Serialization;

namespace NXAI.Integration.Application.Models;

public class UnifiedSummary
{
    [JsonPropertyName("result")]
    public string? Result { get; set; }

    [JsonPropertyName("mainConclusion")]
    public string? MainConclusion { get; set; }

    [JsonPropertyName("mainOrgan")]
    public string? MainOrgan { get; set; }

    [JsonPropertyName("healthScore")]
    public double? HealthScore { get; set; }

    [JsonPropertyName("riskLevel")]
    public string? RiskLevel { get; set; }

    [JsonPropertyName("keywords")]
    public List<string> Keywords { get; set; } = [];
}
