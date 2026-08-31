namespace NXAI.Devices.Application;

public sealed class DeviceContext
{
    public long DeviceId { get; set; }
    public string ProductSn { get; set; } = string.Empty;
    public bool UsageEnabled { get; set; }
    public bool Activated { get; set; }
}
