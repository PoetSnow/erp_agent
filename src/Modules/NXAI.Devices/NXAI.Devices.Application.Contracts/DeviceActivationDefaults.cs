namespace NXAI.Devices.Application.Contracts;

public static class DeviceActivationDefaults
{
    /// <summary>H5 激活页相对路径（拼在 PortalBaseUrl 后）。</summary>
    public const string ActivationRelativePath = "/h5/device/activate";

    public static string BuildActivationUrl(string portalBaseUrl, long deviceId, string productSn)
    {
        if (string.IsNullOrWhiteSpace(portalBaseUrl))
        {
            return string.Empty;
        }

        var baseUrl = portalBaseUrl.TrimEnd('/');
        var query = $"deviceId={deviceId}&sn={Uri.EscapeDataString(productSn)}";
        return $"{baseUrl}{ActivationRelativePath}?{query}";
    }
}
