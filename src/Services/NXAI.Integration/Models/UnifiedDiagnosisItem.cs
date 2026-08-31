using System.Text.Json.Serialization;

namespace NXAI.Integration.Application.Models;

public class UnifiedDiagnosisItem
{
    [JsonPropertyName("type")]
    public string? Type { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("organs")]
    public List<string> Organs { get; set; } = [];

    [JsonPropertyName("risk")]
    public List<string> Risk { get; set; } = [];

    [JsonPropertyName("evidence")]
    public List<string> Evidence { get; set; } = [];
}
