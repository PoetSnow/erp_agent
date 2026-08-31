using System.Text.Json.Serialization;

namespace NXAI.Integration.Application.Models;

/// <summary>
/// 算法无关的统一健康诊断模型（MVP�?
/// </summary>
public class UnifiedHealthResponse
{
    [JsonPropertyName("meta")]
    public UnifiedMeta Meta { get; set; } = new();

    [JsonPropertyName("summary")]
    public UnifiedSummary Summary { get; set; } = new();

    [JsonPropertyName("features")]
    public List<UnifiedFeatureItem> Features { get; set; } = [];

    [JsonPropertyName("diagnosis")]
    public List<UnifiedDiagnosisItem> Diagnosis { get; set; } = [];

    [JsonPropertyName("constitution")]
    public List<UnifiedConstitutionItem> Constitution { get; set; } = [];

    [JsonPropertyName("advices")]
    public UnifiedAdviceCollection Advices { get; set; } = new();

    [JsonPropertyName("modules")]
    public Dictionary<string, object?> Modules { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    [JsonPropertyName("raw")]
    public Dictionary<string, object?>? Raw { get; set; }
}
