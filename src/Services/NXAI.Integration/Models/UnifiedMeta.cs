using System.Text.Json.Serialization;

namespace NXAI.Integration.Application.Models;

public class UnifiedMeta
{
    [JsonPropertyName("recordId")]
    public string? RecordId { get; set; }

    [JsonPropertyName("type")]
    public string? Type { get; set; }

    [JsonPropertyName("algorithm")]
    public string? Algorithm { get; set; }

    [JsonPropertyName("algorithmVersion")]
    public string? AlgorithmVersion { get; set; }

    [JsonPropertyName("success")]
    public bool Success { get; set; }

    [JsonPropertyName("code")]
    public string? Code { get; set; }

    [JsonPropertyName("message")]
    public string? Message { get; set; }

    [JsonPropertyName("logId")]
    public string? LogId { get; set; }

    [JsonPropertyName("createTime")]
    public string? CreateTime { get; set; }

    [JsonPropertyName("score")]
    public double? Score { get; set; }

    [JsonPropertyName("images")]
    public UnifiedImages? Images { get; set; }
}

public class UnifiedImages
{
    [JsonPropertyName("front")]
    public string? Front { get; set; }

    [JsonPropertyName("left")]
    public string? Left { get; set; }

    [JsonPropertyName("right")]
    public string? Right { get; set; }

    [JsonPropertyName("bottom")]
    public string? Bottom { get; set; }
}
