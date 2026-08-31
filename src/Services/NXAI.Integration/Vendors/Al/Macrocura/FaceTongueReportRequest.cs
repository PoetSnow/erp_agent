using System.Text.Json.Serialization;

namespace NXAI.Integration.Application.Vendors.Al.Macrocura;

public sealed class FaceTongueReportRequest
{
    [JsonPropertyName("session_id")]
    public string? SessionId { get; set; }

    [JsonPropertyName("answers")]
    public List<FaceTongueReportAnswer> Answers { get; set; } = [];
}

public sealed class FaceTongueReportAnswer
{
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("value")]
    public string? Value { get; set; }
}
