using System.Text.Json.Serialization;

namespace NXAI.Integration.Application.Models;

public class UnifiedConstitutionItem
{
    [JsonPropertyName("code")]
    public string? Code { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("level")]
    public string? Level { get; set; }

    [JsonPropertyName("score")]
    public double? Score { get; set; }

    [JsonPropertyName("features")]
    public string? Features { get; set; }

    [JsonPropertyName("commonDiseases")]
    public string? CommonDiseases { get; set; }

    [JsonPropertyName("conditioning")]
    public string? Conditioning { get; set; }

    [JsonPropertyName("diet")]
    public UnifiedConstitutionDiet? Diet { get; set; }
}

public class UnifiedConstitutionDiet
{
    [JsonPropertyName("recommend")]
    public List<string> Recommend { get; set; } = [];

    [JsonPropertyName("avoid")]
    public List<string> Avoid { get; set; } = [];
}
