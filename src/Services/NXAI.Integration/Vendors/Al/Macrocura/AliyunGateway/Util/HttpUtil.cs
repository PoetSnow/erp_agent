using System.Net;
using System.Text;
using NXAI.Integration.Application.Vendors.Al.Macrocura.AliyunGateway.Constant;

namespace NXAI.Integration.Application.Vendors.Al.Macrocura.AliyunGateway.Util;

internal static class HttpUtil
{
    public static async Task<(HttpStatusCode StatusCode, string Body, IReadOnlyDictionary<string, string> ResponseHeaders)> HttpPostJsonAsync(
        string host,
        string path,
        string appKey,
        string appSecret,
        int timeoutMs,
        IDictionary<string, string> headers,
        IDictionary<string, string>? querys,
        string jsonBody,
        IList<string> signHeaderList,
        string? appCode = null,
        CancellationToken cancellationToken = default)
    {
        var bodyBytes = Encoding.UTF8.GetBytes(jsonBody);
        var bodys = new Dictionary<string, string> { { string.Empty, jsonBody } };

        headers[HttpHeader.HTTP_HEADER_CONTENT_TYPE] = ContentType.CONTENT_TYPE_JSON;
        if (!ContainsHeader(headers, HttpHeader.HTTP_HEADER_ACCEPT))
        {
            headers[HttpHeader.HTTP_HEADER_ACCEPT] = ContentType.CONTENT_TYPE_JSON;
        }

        headers[HttpHeader.HTTP_HEADER_CONTENT_MD5] = MessageDigestUtil.Base64AndMD5(bodyBytes);

        if (!string.IsNullOrWhiteSpace(appCode))
        {
            headers[HttpHeader.HTTP_HEADER_AUTHORIZATION] = $"APPCODE {appCode}";
        }

        ApplyCaHeaders(headers, appKey, signHeaderList, querys, bodys, includeFormBodyInResource: false, "POST", path, appSecret);

        var requestUri = BuildRequestUri(host, path, querys);
        using var handler = new HttpClientHandler { AutomaticDecompression = DecompressionMethods.All };
        using var client = new HttpClient(handler) { Timeout = TimeSpan.FromMilliseconds(timeoutMs) };
        using var request = new HttpRequestMessage(HttpMethod.Post, requestUri);
        request.Content = new ByteArrayContent(bodyBytes);

        foreach (var kv in headers)
        {
            if (IsContentHeader(kv.Key))
            {
                request.Content.Headers.TryAddWithoutValidation(kv.Key, kv.Value);
            }
            else
            {
                request.Headers.TryAddWithoutValidation(kv.Key, kv.Value);
            }
        }

        using var response = await client.SendAsync(request, cancellationToken);
        var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);
        var responseHeaders = response.Headers
            .Concat(response.Content.Headers)
            .ToDictionary(h => h.Key, h => string.Join(",", h.Value), StringComparer.OrdinalIgnoreCase);

        return (response.StatusCode, responseBody, responseHeaders);
    }

    private static bool ContainsHeader(IDictionary<string, string> headers, string name)
    {
        return headers.Keys.Any(k => string.Equals(k, name, StringComparison.OrdinalIgnoreCase));
    }

    private static bool IsContentHeader(string name)
    {
        return string.Equals(name, HttpHeader.HTTP_HEADER_CONTENT_TYPE, StringComparison.OrdinalIgnoreCase)
            || string.Equals(name, HttpHeader.HTTP_HEADER_CONTENT_MD5, StringComparison.OrdinalIgnoreCase);
    }

    private static void ApplyCaHeaders(
        IDictionary<string, string> headers,
        string appKey,
        IList<string> signHeaderList,
        IDictionary<string, string>? querys,
        IDictionary<string, string>? bodys,
        bool includeFormBodyInResource,
        string method,
        string path,
        string appSecret)
    {
        headers[SystemHeader.X_CA_KEY] = appKey;
        headers[SystemHeader.X_CA_NONCE] = Guid.NewGuid().ToString();
        headers[SystemHeader.X_CA_TIMESTAMP] = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString();
        headers[SystemHeader.X_CA_SIGNATURE_METHOD] = "HmacSHA256";

        var headersToSign = CollectSignHeaderKeys(headers, signHeaderList);
        headers[SystemHeader.X_CA_SIGNATURE_HEADERS] = SignHelper.BuildSignatureHeadersValue(headersToSign);

        var stringToSign = SignHelper.BuildStringToSign(
            method,
            path,
            headers,
            querys,
            bodys,
            signHeaderList,
            includeFormBodyInResource);

        headers[SystemHeader.X_CA_SIGNATURE] = MessageDigestUtil.HmacSha256Sign(stringToSign, appSecret);
    }

    private static List<string> CollectSignHeaderKeys(
        IDictionary<string, string> headers,
        IList<string> signHeaderList)
    {
        var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var h in signHeaderList)
        {
            set.Add(h);
        }

        foreach (var key in headers.Keys)
        {
            if (key.StartsWith(Constants.CA_HEADER_TO_SIGN_PREFIX, StringComparison.OrdinalIgnoreCase)
                && !string.Equals(key, SystemHeader.X_CA_SIGNATURE, StringComparison.OrdinalIgnoreCase)
                && !string.Equals(key, SystemHeader.X_CA_SIGNATURE_HEADERS, StringComparison.OrdinalIgnoreCase))
            {
                set.Add(key);
            }
        }

        return set.OrderBy(h => h.ToLowerInvariant(), StringComparer.Ordinal).ToList();
    }

    private static Uri BuildRequestUri(string host, string path, IDictionary<string, string>? querys)
    {
        var baseUri = host.TrimEnd('/');
        var fullPath = path.StartsWith('/') ? path : "/" + path;

        if (querys == null || querys.Count == 0)
        {
            return new Uri(baseUri + fullPath);
        }

        var sb = new StringBuilder(baseUri + fullPath + "?");
        var first = true;
        foreach (var kv in querys.OrderBy(q => q.Key, StringComparer.Ordinal))
        {
            if (!first)
            {
                sb.Append('&');
            }

            first = false;
            sb.Append(Uri.EscapeDataString(kv.Key));
            if (!string.IsNullOrEmpty(kv.Value))
            {
                sb.Append('=').Append(Uri.EscapeDataString(kv.Value));
            }
        }

        return new Uri(sb.ToString());
    }
}
