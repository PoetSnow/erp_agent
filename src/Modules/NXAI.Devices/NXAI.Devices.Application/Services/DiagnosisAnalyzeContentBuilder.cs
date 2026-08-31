using System.Text.Json;
using NXAI.Devices.Domain.Aggregates;

namespace NXAI.Devices.Application.Services;

/// <summary>
/// 各模态分析请求 Content JSON 构建器。
/// </summary>
internal static class DiagnosisAnalyzeContentBuilder
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public static string BuildFace(long deviceId, long patientId,  FaceDiagnosis entity) =>
        JsonSerializer.Serialize(new
        {
            deviceId,
            patientId,
            images = new
            {
                front = entity.ImageFront,
                left = entity.ImageLeft,
                right = entity.ImageRight
            }
        }, JsonOptions);

    public static string BuildTongue(long deviceId, long patientId, TongueDiagnosis entity) =>
        JsonSerializer.Serialize(new
        {
            deviceId,
            patientId,
            images = new
            {
                front = entity.ImageFront,
                bottom = entity.ImageBottom
            }
        }, JsonOptions);

    public static string BuildPulse(long deviceId, long patientId,  PulseDiagnosis entity) =>
        JsonSerializer.Serialize(new
        {
            deviceId,
            patientId,
            pulsePayload = entity.PulsePayloadJson,
            pulseLeft = entity.PulseLeftJson,
            pulseRight = entity.PulseRightJson
        }, JsonOptions);
}
