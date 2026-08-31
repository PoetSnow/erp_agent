using System.Text.Json.Serialization;

namespace NXAI.Devices.Application.Contracts.Dtos;

/// <summary>
/// 设备产品信息（登录 / profile 统一 result 结构）。
/// </summary>
public class DeviceProductResultDto
{
    [JsonPropertyName("product_sn")]
    public string ProductSn { get; set; } = string.Empty;

    [JsonPropertyName("android_device_sn")]
    public string AndroidDeviceSn { get; set; } = string.Empty;

    [JsonPropertyName("pulse_device_sn")]
    public string PulseDeviceSn { get; set; } = string.Empty;

    [JsonPropertyName("api_address")]
    public string ApiAddress { get; set; } = string.Empty;

    [JsonPropertyName("region")]
    public string Region { get; set; } = string.Empty;

    [JsonPropertyName("market")]
    public string Market { get; set; } = string.Empty;

    /// <summary>业务状态：0 未开通 1 待激活 2 正常可用 9 冻结。</summary>
    [JsonPropertyName("status")]
    public int Status { get; set; }

    [JsonPropertyName("activate_scene")]
    public string ActivateScene { get; set; } = string.Empty;

    [JsonPropertyName("activate_url")]
    public string? ActivateUrl { get; set; }

    [JsonPropertyName("phone")]
    public string Phone { get; set; } = string.Empty;

    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;

    [JsonPropertyName("is_voice")]
    public int IsVoice { get; set; }

    [JsonPropertyName("is_show_battery")]
    public int IsShowBattery { get; set; }
}
