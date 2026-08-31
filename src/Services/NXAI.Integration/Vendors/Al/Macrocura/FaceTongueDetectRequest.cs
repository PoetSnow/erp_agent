using System.Text.Json.Serialization;

namespace NXAI.Integration.Application.Vendors.Al.Macrocura;

/// <summary>
/// 面舌诊断 API 请求体。tf_image、ff_image、tb_image 至少填一个�?
/// </summary>
public class FaceTongueDetectRequest
{
    /// <summary>
    /// 应用场景�?=问答推断（推荐）�?=直接生成报告
    /// </summary>
    [JsonPropertyName("scene")]
    public int Scene { get; set; } = 1;

    [JsonPropertyName("ff_image")]
    public string? FfImage { get; set; }

    [JsonPropertyName("tf_image")]
    public string? TfImage { get; set; }

    [JsonPropertyName("tb_image")]
    public string? TbImage { get; set; }

    [JsonPropertyName("gender")]
    public string? Gender { get; set; }
}
