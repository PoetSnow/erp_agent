using System.Text.Json;
using System.Text.Json.Serialization;
using NXAI.Integration.Application.Adapters.Common;

namespace NXAI.Integration.Application.Adapters.Vendor;

public class MacrocuraApiResponse
{
    [JsonPropertyName("code")]
    public int Code { get; set; }

    [JsonPropertyName("success")]
    public bool Success { get; set; }

    [JsonPropertyName("msg")]
    public string? Msg { get; set; }

    [JsonPropertyName("data")]
    public MacrocuraDataDto? Data { get; set; }

    [JsonPropertyName("log_id")]
    public string? LogId { get; set; }
}

public class MacrocuraDataDto
{
    [JsonPropertyName("score")]
    public double Score { get; set; }

    [JsonPropertyName("features")]
    public List<ApiFeatureItem>? Features { get; set; }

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

    [JsonPropertyName("advices")]
    public ApiAdviceCollection? Advices { get; set; }

    [JsonPropertyName("ff_url")]
    public string? FfUrl { get; set; }

    [JsonPropertyName("tf_url")]
    public string? TfUrl { get; set; }

    [JsonPropertyName("tb_url")]
    public string? TbUrl { get; set; }

    [JsonPropertyName("uuid")]
    public string? Uuid { get; set; }

    [JsonPropertyName("tf_detect_matches")]
    public JsonElement TfDetectMatches { get; set; }
}
