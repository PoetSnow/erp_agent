using System.Text.Json.Serialization;

namespace NXAI.Integration.Application.Models;

public class UnifiedFeatureItem
{
    [JsonPropertyName("code")]
    public string? Code { get; set; }

    [JsonPropertyName("category")]
    public string? Category { get; set; }

    [JsonPropertyName("group")]
    public string? Group { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("status")]
    public string? Status { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("relatedOrgans")]
    public List<string> RelatedOrgans { get; set; } = [];

    [JsonPropertyName("source")]
    public UnifiedFeatureSource? Source { get; set; }
}

public class UnifiedFeatureSource
{
    [JsonPropertyName("algorithm")]
    public string? Algorithm { get; set; }

    [JsonPropertyName("field")]
    public string? Field { get; set; }
}
