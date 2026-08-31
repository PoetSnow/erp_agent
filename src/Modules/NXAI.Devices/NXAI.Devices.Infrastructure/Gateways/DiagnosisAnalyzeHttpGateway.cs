using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NXAI.Customer.Application.Contracts.Interfaces;
using NXAI.Devices.Application.Contracts.Integration;
using NXAI.Devices.Application.Contracts.Options;
using NXAI.Devices.Domain.Models;
using NXAI.Devices.Domain.Ports;
using NXAI.Devices.Infrastructure.Gateways;

namespace NXAI.Devices.Infrastructure.Gateways;

/// <summary>
/// 私有化租户：HTTP 同步调用平台 Integration（载荷含 algorithmSnapshot，Integration 不查库）。
/// </summary>
internal sealed class DiagnosisAnalyzeHttpGateway(
    IHttpClientFactory httpClientFactory,
    IOptions<DiagnosisTransportOptions> transportOptions,
    ITenantRuntimeContext tenantRuntime,
    ILogger<DiagnosisAnalyzeHttpGateway> logger) : IDiagnosisAnalyzeGateway
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public async Task<DiagnosisAnalyzeGatewayResult> RequestAnalyzeAsync(
        AIAnalyzeContext context,
        CancellationToken cancellationToken = default)
    {
        var message = DiagnosisAnalyzeCapMapper.ToRequested(context);
        var baseUrl = ResolveIntegrationBaseUrl();
        if (string.IsNullOrWhiteSpace(baseUrl))
        {
            return DiagnosisAnalyzeGatewayResult.FromFailed(new Application.Contracts.Integration.DeviceAnalyzeFailedMessage
            {
                RequestId = message.RequestId,
                SessionId = message.SessionId,
                ErrorCode = "INTEGRATION_URL_MISSING",
                ErrorMessage = "未配置 Integration BaseUrl",
                FailedAt = DateTime.UtcNow,
            });
        }

        var path = $"/v1/{message.Modality.Trim().ToLowerInvariant()}/analyze";
        var url = $"{baseUrl.TrimEnd('/')}{path}";

        try
        {
            var client = httpClientFactory.CreateClient(nameof(DiagnosisAnalyzeHttpGateway));
            var response = await client.PostAsJsonAsync(url, MapToIntegrationBody(message), JsonOptions, cancellationToken);
            var body = await response.Content.ReadFromJsonAsync<IntegrationHttpAnalyzeResponse>(JsonOptions, cancellationToken);

            if (body is null)
            {
                return DiagnosisAnalyzeGatewayResult.FromFailed(new Application.Contracts.Integration.DeviceAnalyzeFailedMessage
                {
                    RequestId = message.RequestId,
                    SessionId = message.SessionId,
                    ErrorCode = "INTEGRATION_EMPTY_BODY",
                    ErrorMessage = "Integration 响应为空",
                    FailedAt = DateTime.UtcNow,
                });
            }

            if (string.Equals(body.Status, "failed", StringComparison.OrdinalIgnoreCase) || body.Error is not null)
            {
                return DiagnosisAnalyzeGatewayResult.FromFailed(new Application.Contracts.Integration.DeviceAnalyzeFailedMessage
                {
                    RequestId = body.RequestId,
                    SessionId = body.SessionId,
                    ErrorCode = body.Error?.Code ?? "ANALYZE_FAILED",
                    ErrorMessage = body.Error?.Message ?? "分析失败",
                    FailedAt = DateTime.UtcNow,
                });
            }

            return DiagnosisAnalyzeGatewayResult.FromCompleted(new Application.Contracts.Integration.DeviceAnalyzeCompletedMessage
            {
                RequestId = body.RequestId,
                SessionId = body.SessionId,
                Status = body.Status,
                Unified = body.Unified,
                Questions = body.Questions?.Select(q => new Application.Contracts.Integration.DeviceFaceQuestionMessage
                {
                    SubjectId = q.SubjectId,
                    Title = q.Title,
                    Options = q.Options?.Select(o => new Application.Contracts.Integration.DeviceFaceAnswerOptionMessage
                    {
                        AnswerCode = o.AnswerCode,
                        AnswerText = o.AnswerText,
                    }).ToList() ?? [],
                }).ToList() ?? [],
                IsFinalResult = body.IsFinalResult,
                VendorRef = body.VendorRef,
                CompletedAt = DateTime.UtcNow,
            });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Integration HTTP failed SessionId={SessionId}", message.SessionId);
            return DiagnosisAnalyzeGatewayResult.FromFailed(new Application.Contracts.Integration.DeviceAnalyzeFailedMessage
            {
                RequestId = message.RequestId,
                SessionId = message.SessionId,
                ErrorCode = "INTEGRATION_HTTP_ERROR",
                ErrorMessage = ex.Message,
                FailedAt = DateTime.UtcNow,
            });
        }
    }

    private string ResolveIntegrationBaseUrl()
    {
        if (!string.IsNullOrWhiteSpace(transportOptions.Value.IntegrationBaseUrl))
        {
            return transportOptions.Value.IntegrationBaseUrl;
        }

        return tenantRuntime.IsConfigured ? tenantRuntime.IntegrationBaseUrl : string.Empty;
    }

    private static object MapToIntegrationBody(Application.Contracts.Integration.DeviceAnalyzeRequestedMessage message) =>
        new
        {
            message.RequestId,
            message.SessionId,
            message.DeviceId,
            message.Modality,
            message.Action,
            images = message.Images,
            message.Gender,
            message.PulsePayload,
            algorithmSnapshot = message.AlgorithmSnapshot,
            message.PublishedAt,
        };

    private sealed class IntegrationHttpAnalyzeResponse
    {
        public string RequestId { get; set; } = string.Empty;
        public long SessionId { get; set; }
        public string Status { get; set; } = "completed";
        public JsonElement? Unified { get; set; }
        public List<IntegrationQuestion>? Questions { get; set; }
        public bool IsFinalResult { get; set; } = true;
        public string? VendorRef { get; set; }
        public IntegrationError? Error { get; set; }
    }

    private sealed class IntegrationQuestion
    {
        public string SubjectId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public List<IntegrationAnswerOption>? Options { get; set; }
    }

    private sealed class IntegrationAnswerOption
    {
        public string AnswerCode { get; set; } = string.Empty;
        public string AnswerText { get; set; } = string.Empty;
    }

    private sealed class IntegrationError
    {
        public string Code { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
}
