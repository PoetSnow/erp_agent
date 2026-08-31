using NXAI.Devices.Application.Contracts.Enums;

namespace NXAI.Devices.Application.Contracts.Dtos;

public class DeviceLoginDto
{
    /// <summary>安卓主板 SN。</summary>
    public string AndroidMainboardSn { get; set; } = string.Empty;

    /// <summary>脉诊传感器主板 SN。</summary>
    public string PulseMainboardSn { get; set; } = string.Empty;
}

/// <summary>
/// 设备启动/登录公共信息（登录与 profile 共用）。
/// </summary>
public class DeviceBootstrapDto
{
    public long DeviceId { get; set; }

    /// <summary>设备编号（成品 SN）。</summary>
    public string DeviceNo { get; set; } = string.Empty;

    public string ProductSn { get; set; } = string.Empty;
    public string AndroidMainboardSn { get; set; } = string.Empty;
    public string PulseMainboardSn { get; set; } = string.Empty;
    public long ProductId { get; set; }
    public string HardwareProfileJson { get; set; } = "{}";

    public bool UsageEnabled { get; set; }
    public bool Activated { get; set; }
    public DeviceActivationStatus ActivationStatus { get; set; }
    public long? ServiceRegionId { get; set; }
    public int DeviceStatus { get; set; }

    /// <summary>业务 API 基址（来自服务区域 ApiBaseUrl）。</summary>
    public string ApiBaseUrl { get; set; } = string.Empty;

    /// <summary>H5 激活页完整 URL（用于展示二维码）。</summary>
    public string ActivationUrl { get; set; } = string.Empty;

    /// <summary>服务区域配置快照。</summary>
    public DeviceServiceRegionDto? ServiceRegion { get; set; }

    public bool BatteryMonitorSupported { get; set; }
    public bool MicrophoneSupported { get; set; }
    public bool SpeakerSupported { get; set; }
}

public class DeviceLoginResultDto : DeviceBootstrapDto
{
    public string DeviceToken { get; set; } = string.Empty;
}

public class DeviceProfileDto : DeviceBootstrapDto;

public class DeviceServiceRegionDto
{
    public long Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ApiBaseUrl { get; set; } = string.Empty;
    public string PortalBaseUrl { get; set; } = string.Empty;
    public string AppUiProfile { get; set; } = "{}";
    public bool Status { get; set; }
}

public class ProductionDeviceRegistrationDto
{
    public string ProductSn { get; set; } = string.Empty;
    public string AndroidMainboardSn { get; set; } = string.Empty;
    public string PulseMainboardSn { get; set; } = string.Empty;
    public long ProductId { get; set; }
    public long ProductUnitId { get; set; }
    public long StockInboundId { get; set; }
    public string HardwareProfileJson { get; set; } = "{}";
}

public class SalesOutboundDeviceSyncDto
{
    public long StockOutboundId { get; set; }
    public long? ServiceRegionId { get; set; }
    public long? CustomerId { get; set; }
    public IReadOnlyList<string> ProductSerialNos { get; set; } = [];
}
