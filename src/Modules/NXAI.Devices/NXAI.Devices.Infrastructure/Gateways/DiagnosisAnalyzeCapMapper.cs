using System.Text.Json;
using NXAI.Devices.Application.Contracts.Integration;
using NXAI.Devices.Domain.Models;

namespace NXAI.Devices.Infrastructure.Gateways;

/// <summary>
/// 将 <see cref="AIAnalyzeContext"/> 映射为设备域 CAP 消息。
/// </summary>
internal static class DiagnosisAnalyzeCapMapper
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public static DeviceAnalyzeRequestedMessage ToRequested(AIAnalyzeContext context, string? requestId = null)
    {
        var content = ParseContent(context.Content);
        var modality = context.Type.Trim().ToLowerInvariant();

        return new DeviceAnalyzeRequestedMessage
        {
            RequestId = string.IsNullOrWhiteSpace(requestId) ? Guid.NewGuid().ToString("N") : requestId,
            SessionId = context.DiagnosisId,
            DeviceId = content.DeviceId,
            Modality = modality,
            Action = "analyze",
            Images = BuildImages(modality, content),
            PulsePayload = BuildPulsePayload(modality, content),
            AlgorithmSnapshot = new DeviceAlgorithmSnapshotMessage
            {
                ProviderId = context.ProviderId,
                ProviderCode = context.AlgorithmCode,
                Modality = context.Modality,
                Endpoint = context.ServiceUrl,
                ConfigJson = context.AlgorithmJson
            },
            PublishedAt = DateTime.UtcNow
        };
    }

    private static DeviceAnalyzeImageUrlsMessage? BuildImages(string modality, AnalyzeContentDto content)
    {
        if (content.Images is null || modality is "pulse")
        {
            return null;
        }

        return new DeviceAnalyzeImageUrlsMessage
        {
            Front = content.Images.Front,
            Bottom = content.Images.Bottom,
            Left = content.Images.Left,
            Right = content.Images.Right
        };
    }

    private static string? BuildPulsePayload(string modality, AnalyzeContentDto content)
    {
        if (modality is not "pulse")
        {
            return null;
        }

        if (!string.IsNullOrWhiteSpace(content.PulsePayload))
        {
            return content.PulsePayload;
        }

        return JsonSerializer.Serialize(new
        {
            content.PulsePayload,
            content.PulseLeft,
            content.PulseRight,
            content.PatientId,
            content.BodyPartId
        }, JsonOptions);
    }

    private static AnalyzeContentDto ParseContent(string contentJson)
    {
        if (string.IsNullOrWhiteSpace(contentJson))
        {
            return new AnalyzeContentDto();
        }

        return JsonSerializer.Deserialize<AnalyzeContentDto>(contentJson, JsonOptions)
               ?? new AnalyzeContentDto();
    }

    private sealed class AnalyzeContentDto
    {
        public long DeviceId { get; set; }
        public long PatientId { get; set; }
        public long BodyPartId { get; set; }
        public AnalyzeImagesDto? Images { get; set; }
        public string? PulsePayload { get; set; }
        public string? PulseLeft { get; set; }
        public string? PulseRight { get; set; }
    }

    private sealed class AnalyzeImagesDto
    {
        public string? Front { get; set; }
        public string? Bottom { get; set; }
        public string? Left { get; set; }
        public string? Right { get; set; }
    }
}
