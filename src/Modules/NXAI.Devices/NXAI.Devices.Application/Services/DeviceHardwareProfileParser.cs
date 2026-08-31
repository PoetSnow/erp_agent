using System.Text.Json;

namespace NXAI.Devices.Application.AppServices;

internal static class DeviceHardwareProfileParser
{
    public static (bool BatteryMonitorSupported, bool MicrophoneSupported, bool SpeakerSupported) Parse(string? hardwareProfileJson)
    {
        if (string.IsNullOrWhiteSpace(hardwareProfileJson))
        {
            return (false, false, false);
        }

        try
        {
            using var doc = JsonDocument.Parse(hardwareProfileJson);
            var root = doc.RootElement;
            return (
                ReadBool(root, "batteryMonitor", "battery"),
                ReadBool(root, "microphone", "mic"),
                ReadBool(root, "speaker"));
        }
        catch (JsonException)
        {
            return (false, false, false);
        }
    }

    private static bool ReadBool(JsonElement root, params string[] propertyNames)
    {
        foreach (var name in propertyNames)
        {
            if (!root.TryGetProperty(name, out var value))
            {
                continue;
            }

            return value.ValueKind switch
            {
                JsonValueKind.True => true,
                JsonValueKind.False => false,
                JsonValueKind.String when bool.TryParse(value.GetString(), out var parsed) => parsed,
                _ => false,
            };
        }

        return false;
    }
}
