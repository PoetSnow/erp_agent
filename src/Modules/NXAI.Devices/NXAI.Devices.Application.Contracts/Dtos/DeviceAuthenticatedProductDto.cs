using System.Text.Json.Serialization;
using NXAI.Devices.Application.Contracts.Dtos;

namespace NXAI.Devices.Application.Contracts.Dtos;

/// <summary>
/// 登录成功后的产品信息（含会话 token，token 不写入 JSON body）。
/// </summary>
public sealed class DeviceAuthenticatedProductDto : DeviceProductResultDto
{
    [JsonIgnore]
    public string DeviceToken { get; set; } = string.Empty;
}
