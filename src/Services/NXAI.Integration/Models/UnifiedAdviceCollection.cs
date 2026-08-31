using System.Text.Json.Serialization;

namespace NXAI.Integration.Application.Models;

public class UnifiedAdviceCollection
{
    [JsonPropertyName("diet")]
    public List<UnifiedAdviceEntry> Diet { get; set; } = [];

    [JsonPropertyName("exercise")]
    public List<UnifiedAdviceEntry> Exercise { get; set; } = [];

    [JsonPropertyName("sleep")]
    public List<UnifiedAdviceEntry> Sleep { get; set; } = [];

    [JsonPropertyName("emotion")]
    public List<UnifiedAdviceEntry> Emotion { get; set; } = [];

    [JsonPropertyName("medicine")]
    public List<UnifiedAdviceEntry> Medicine { get; set; } = [];

    [JsonPropertyName("acupoint")]
    public List<UnifiedAdviceEntry> Acupoint { get; set; } = [];

    [JsonPropertyName("musicTherapy")]
    public List<UnifiedAdviceEntry> MusicTherapy { get; set; } = [];

    [JsonPropertyName("moxibustion")]
    public List<UnifiedAdviceEntry> Moxibustion { get; set; } = [];

    [JsonPropertyName("other")]
    public List<UnifiedAdviceEntry> Other { get; set; } = [];
}

public class UnifiedAdviceEntry
{
    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [JsonPropertyName("content")]
    public string? Content { get; set; }

    [JsonPropertyName("kind")]
    public string? Kind { get; set; }
}
