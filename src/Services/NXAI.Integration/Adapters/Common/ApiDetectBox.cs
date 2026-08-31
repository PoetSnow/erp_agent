using System.Text.Json.Serialization;

namespace NXAI.Integration.Application.Adapters.Common;

/// <summary>
/// 舌象检测框
/// </summary>
public class ApiDetectBox
{
    [JsonPropertyName("left_x")]
    public int LeftX { get; set; }

    [JsonPropertyName("left_y")]
    public int LeftY { get; set; }

    [JsonPropertyName("right_x")]
    public int RightX { get; set; }

    [JsonPropertyName("right_y")]
    public int RightY { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }
}
