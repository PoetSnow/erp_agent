namespace NXAI.Devices.Application.Contracts;

public static class DeviceTokenDefaults
{
    public const string HeaderName = "X-Device-Token";
    public const string CacheKeyPrefix = "device:token:";
    public static readonly TimeSpan SessionTtl = TimeSpan.FromDays(36500);
}

public sealed class DeviceSessionCacheDto
{
    public long DeviceId { get; set; }
    public string ProductSn { get; set; } = string.Empty;
    public string AndroidMainboardSn { get; set; } = string.Empty;
    public string PulseMainboardSn { get; set; } = string.Empty;
    public long ProductId { get; set; }
    public string HardwareProfileJson { get; set; } = "{}";
    public bool UsageEnabled { get; set; }
    public bool Activated { get; set; }
    public long? ServiceRegionId { get; set; }
    public long? LegacyCustomerId { get; set; }
    public int DeviceStatus { get; set; }
}
