using System.Text.Json;
using NXAI.Integration.Application.Vendors.Al.Macrocura.AliyunGateway.Constant;
using NXAI.Integration.Application.Vendors.Al.Macrocura.AliyunGateway.Util;

namespace NXAI.Integration.Application.Vendors.Al.Macrocura;

public sealed class AlGatewayApiClient(ILogger<AlGatewayApiClient> logger)
{
    private const string DiagnosePath = "/diagnose/face-tongue/result/";
    private const string ReportPath = "/diagnose/face-tongue/report/";
    private const int TimeoutMs = 60_000;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    };

    public Task<AlApiResult> DiagnoseAsync(
        string host, string key, string secret, string? appCode,
        FaceTongueDetectRequest request,
        CancellationToken cancellationToken = default) =>
        PostAsync(host, key, secret, appCode, DiagnosePath, JsonSerializer.Serialize(request, JsonOptions), request, cancellationToken);

    public Task<AlApiResult> GetReportAsync(
        string host, string key, string secret, string? appCode,
        FaceTongueReportRequest request,
        CancellationToken cancellationToken = default) =>
        PostAsync(host, key, secret, appCode, ReportPath, JsonSerializer.Serialize(request, JsonOptions), null, cancellationToken);

    private async Task<AlApiResult> PostAsync(
        string host, string key, string secret, string? appCode,
        string path, string jsonBody,
        FaceTongueDetectRequest? detectRequest,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(host);
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        ArgumentException.ThrowIfNullOrWhiteSpace(secret);
        if (detectRequest is not null)
        {
            ValidateDetectRequest(detectRequest);
        }

        logger.LogInformation("AL gateway POST {Path} body={Body}", path, jsonBody);

        var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var querys = new Dictionary<string, string>(StringComparer.Ordinal);
        var signHeader = new List<string> { SystemHeader.X_CA_TIMESTAMP };

        var (statusCode, body, responseHeaders) = await HttpUtil.HttpPostJsonAsync(
            host.TrimEnd('/'), path, key, secret, TimeoutMs,
            headers, querys, jsonBody, signHeader,
            string.IsNullOrWhiteSpace(appCode) ? null : appCode.Trim(),
            cancellationToken);

        if (responseHeaders.TryGetValue("X-Ca-Error-Message", out var errorMessage))
        {
            logger.LogWarning("Gateway signature info: {ErrorMessage}", errorMessage);
        }

        return new AlApiResult
        {
            HttpStatusCode = (int)statusCode,
            RawBody = body,
            Parsed = TryParseJson(body)
        };
    }

    private static void ValidateDetectRequest(FaceTongueDetectRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.FfImage)
            && string.IsNullOrWhiteSpace(request.TfImage)
            && string.IsNullOrWhiteSpace(request.TbImage))
        {
            throw new ArgumentException("ff_image?tf_image?tb_image ?????????? URL?");
        }
    }

    private static JsonElement? TryParseJson(string body)
    {
        if (string.IsNullOrWhiteSpace(body))
        {
            return null;
        }

        try
        {
            using var doc = JsonDocument.Parse(body);
            return doc.RootElement.Clone();
        }
        catch
        {
            return null;
        }
    }
}

public sealed class AlApiResult
{
    public int HttpStatusCode { get; set; }
    public string RawBody { get; set; } = string.Empty;
    public JsonElement? Parsed { get; set; }
}
