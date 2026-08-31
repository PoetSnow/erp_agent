using System.Text.Json;

namespace NXAI.Devices.Application.AppServices;

internal static class ServiceRegionUiProfileParser
{
    public static (string Phone, string Email) Parse(string? appUiProfileJson)
    {
        if (string.IsNullOrWhiteSpace(appUiProfileJson))
        {
            return (string.Empty, string.Empty);
        }

        try
        {
            using var doc = JsonDocument.Parse(appUiProfileJson);
            var root = doc.RootElement;
            return (
                ReadString(root, "phone", "supportPhone", "contactPhone"),
                ReadString(root, "email", "supportEmail", "contactEmail"));
        }
        catch (JsonException)
        {
            return (string.Empty, string.Empty);
        }
    }

    private static string ReadString(JsonElement root, params string[] propertyNames)
    {
        foreach (var name in propertyNames)
        {
            if (root.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String)
            {
                return value.GetString()?.Trim() ?? string.Empty;
            }
        }

        return string.Empty;
    }
}
