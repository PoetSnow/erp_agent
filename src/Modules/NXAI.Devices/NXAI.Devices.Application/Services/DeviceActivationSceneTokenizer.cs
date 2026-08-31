using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace NXAI.Devices.Application.AppServices;

/// <summary>
/// 生成设备激活场景令牌（activate_scene）：JSON 载荷 + HMAC 签名，供 H5 激活页校验。
/// </summary>
public sealed class DeviceActivationSceneTokenizer(IConfiguration configuration)
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public string Create(long deviceId, string productSn)
    {
        var payload = JsonSerializer.Serialize(new ActivationScenePayload
        {
            DeviceId = deviceId,
            ProductSn = productSn,
            IssuedAt = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
        }, JsonOptions);

        var payloadBytes = Encoding.UTF8.GetBytes(payload);
        var signature = HMACSHA256.HashData(ResolveSigningKey(), payloadBytes);
        return $"{Base64UrlEncode(payloadBytes)}.{Base64UrlEncode(signature)}";
    }

    private byte[] ResolveSigningKey()
    {
        var configured = configuration["Device:ActivationSceneSigningKey"];
        if (!string.IsNullOrWhiteSpace(configured))
        {
            return Encoding.UTF8.GetBytes(configured.Trim());
        }

        return Encoding.UTF8.GetBytes(
            configuration["Device:ActivationSceneSigningKeyFallback"] ?? "nxai-device-activation-scene");
    }

    private static string Base64UrlEncode(byte[] data) =>
        Convert.ToBase64String(data).TrimEnd('=').Replace('+', '-').Replace('/', '_');

    private sealed class ActivationScenePayload
    {
        public long DeviceId { get; set; }
        public string ProductSn { get; set; } = string.Empty;
        public long IssuedAt { get; set; }
    }
}
