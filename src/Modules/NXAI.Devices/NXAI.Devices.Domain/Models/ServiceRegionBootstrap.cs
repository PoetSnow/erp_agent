namespace NXAI.Devices.Domain.Models;

/// <summary>
/// 设备启动所需的服务区域快照。
/// </summary>
public sealed class ServiceRegionBootstrap
{
    public long Id { get; init; }
    public string Code { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string ApiBaseUrl { get; init; } = string.Empty;
    public string PortalBaseUrl { get; init; } = string.Empty;
    public string AppUiProfile { get; init; } = "{}";
    public bool Status { get; init; }
}
