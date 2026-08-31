using System.Text;
using NXAI.Integration.Application.Vendors.Al.Macrocura.AliyunGateway.Constant;

namespace NXAI.Integration.Application.Vendors.Al.Macrocura.AliyunGateway.Util;

internal static class SignHelper
{
    private static readonly HashSet<string> ExcludedSignHeaders = new(StringComparer.OrdinalIgnoreCase)
    {
        SystemHeader.X_CA_SIGNATURE,
        SystemHeader.X_CA_SIGNATURE_HEADERS,
        HttpHeader.HTTP_HEADER_ACCEPT,
        HttpHeader.HTTP_HEADER_CONTENT_MD5,
        HttpHeader.HTTP_HEADER_CONTENT_TYPE,
        HttpHeader.HTTP_HEADER_DATE
    };

    public static string BuildStringToSign(
        string method,
        string path,
        IDictionary<string, string> headers,
        IDictionary<string, string>? querys,
        IDictionary<string, string>? bodys,
        IList<string> signHeaderList,
        bool includeFormBodyInResource)
    {
        var sb = new StringBuilder();
        sb.Append(method.ToUpperInvariant()).Append(Constants.LF);
        sb.Append(GetHeader(headers, HttpHeader.HTTP_HEADER_ACCEPT)).Append(Constants.LF);
        sb.Append(GetHeader(headers, HttpHeader.HTTP_HEADER_CONTENT_MD5)).Append(Constants.LF);
        sb.Append(GetHeader(headers, HttpHeader.HTTP_HEADER_CONTENT_TYPE)).Append(Constants.LF);
        sb.Append(GetHeader(headers, HttpHeader.HTTP_HEADER_DATE)).Append(Constants.LF);

        var headersToSign = CollectSignHeaders(headers, signHeaderList);
        foreach (var key in headersToSign)
        {
            var value = GetHeader(headers, key);
            sb.Append(key.ToLowerInvariant())
                .Append(Constants.SPE2)
                .Append(value ?? string.Empty)
                .Append(Constants.LF);
        }

        sb.Append(BuildResource(path, querys, bodys, includeFormBodyInResource));
        return sb.ToString();
    }

    public static string BuildSignatureHeadersValue(IList<string> signHeaderKeys)
    {
        return string.Join(Constants.SPE1, signHeaderKeys.Select(h => h.ToLowerInvariant()));
    }

    private static List<string> CollectSignHeaders(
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
                && !ExcludedSignHeaders.Contains(key))
            {
                set.Add(key);
            }
        }

        return set.OrderBy(h => h.ToLowerInvariant(), StringComparer.Ordinal).ToList();
    }

    private static string BuildResource(
        string path,
        IDictionary<string, string>? querys,
        IDictionary<string, string>? bodys,
        bool includeFormBodyInResource)
    {
        var paramMap = new SortedDictionary<string, string>(StringComparer.Ordinal);
        if (querys != null)
        {
            foreach (var kv in querys)
            {
                paramMap[kv.Key] = kv.Value;
            }
        }

        if (includeFormBodyInResource && bodys != null)
        {
            foreach (var kv in bodys)
            {
                if (!string.IsNullOrEmpty(kv.Key))
                {
                    paramMap[kv.Key] = kv.Value;
                }
            }
        }

        if (paramMap.Count == 0)
        {
            return path;
        }

        var sb = new StringBuilder(path);
        sb.Append('?');
        var first = true;
        foreach (var kv in paramMap)
        {
            if (!first)
            {
                sb.Append('&');
            }

            first = false;
            if (string.IsNullOrEmpty(kv.Value))
            {
                sb.Append(kv.Key);
            }
            else
            {
                sb.Append(kv.Key).Append('=').Append(kv.Value);
            }
        }

        return sb.ToString();
    }

    private static string GetHeader(IDictionary<string, string> headers, string name)
    {
        foreach (var kv in headers)
        {
            if (string.Equals(kv.Key, name, StringComparison.OrdinalIgnoreCase))
            {
                return kv.Value;
            }
        }

        return string.Empty;
    }
}
