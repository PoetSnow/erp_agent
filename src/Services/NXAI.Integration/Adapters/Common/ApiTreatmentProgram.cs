using System.Text.Json.Serialization;

namespace NXAI.Integration.Application.Adapters.Common;

/// <summary>
/// 调理方案（算法 B 通用）
/// </summary>
public class ApiTreatmentProgram
{
    [JsonPropertyName("diseaseTags")]
    public string? DiseaseTags { get; set; }

    [JsonPropertyName("symptomsIntroduction")]
    public string? SymptomsIntroduction { get; set; }

    [JsonPropertyName("clinicalExperience")]
    public string? ClinicalExperience { get; set; }

    [JsonPropertyName("remarks")]
    public string? Remarks { get; set; }

    [JsonPropertyName("specificProgram")]
    public List<ApiSpecificProgramItem>? SpecificProgram { get; set; }
}

public class ApiSpecificProgramItem
{
    [JsonPropertyName("moxibustionOrder")]
    public string? MoxibustionOrder { get; set; }

    [JsonPropertyName("acupointHealth")]
    public List<ApiAcupointItem>? AcupointHealth { get; set; }
}
