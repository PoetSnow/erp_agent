using System.Text.Json;

namespace NXAI.Integration.Application.Vendors.Config;

/// <summary>
/// 按厂商族解析快照 ConfigJson → 强类型。字段名兼容 Console 入库写法。
/// </summary>
public static class VendorConfigParser
{
    public static XaVendorConfig ParseXa(string? configJson)
    {
        if (!TryGetRoot(configJson, out var root))
        {
            return new XaVendorConfig();
        }

        return new XaVendorConfig
        {
            SecretId = GetString(root, "SecretId", "secretId", "secret_id"),
            SecretKey = GetString(root, "SecretKey", "secretKey", "secret_key"),
            NotifyUrl = GetString(root, "notifyUrl", "NotifyUrl", "notify_url")
        };
    }

    public static AlVendorConfig ParseAl(string? configJson)
    {
        if (!TryGetRoot(configJson, out var root))
        {
            return new AlVendorConfig();
        }

        return new AlVendorConfig
        {
            AppKey = GetString(root, "AppKey", "appKey", "app_key", "Key", "key"),
            AppSecret = GetString(root, "AppSecret", "appSecret", "app_secret", "Secret", "secret"),
            AppCode = GetString(root, "AppCode", "appCode", "app_code")
        };
    }

    public static PfVendorConfig ParsePf(string? configJson)
    {
        if (!TryGetRoot(configJson, out var root))
        {
            return new PfVendorConfig();
        }

        var native = GetString(root, "nativeDirectory", "NativeDirectory", "dllPath", "DllPath");
        return new PfVendorConfig
        {
            NativeDirectory = string.IsNullOrWhiteSpace(native) ? null : native
        };
    }

    private static bool TryGetRoot(string? configJson, out JsonElement root)
    {
        root = default;
        if (string.IsNullOrWhiteSpace(configJson))
        {
            return false;
        }

        try
        {
            using var doc = JsonDocument.Parse(configJson);
            root = doc.RootElement.Clone();
            return root.ValueKind == JsonValueKind.Object;
        }
        catch
        {
            return false;
        }
    }

    private static string GetString(JsonElement root, params string[] names)
    {
        foreach (var name in names)
        {
            if (root.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String)
            {
                return value.GetString() ?? string.Empty;
            }
        }

        return string.Empty;
    }
}
