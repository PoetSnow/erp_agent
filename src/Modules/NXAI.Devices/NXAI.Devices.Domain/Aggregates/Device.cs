using NXAI.Infra.Repository;

namespace NXAI.Devices.Domain.Aggregates;

/// <summary>
/// 设备档案聚合根。
/// </summary>
public class Device : EfFullAuditEntity
{
    /// <summary>成品 SN 最大长度。</summary>
    public static readonly int ProductSn_MaxLength = 64;
    /// <summary>Board Sn最大长度。</summary>
    public static readonly int BoardSn_MaxLength = 64;
    /// <summary>硬件配置 JSON最大长度。</summary>
    public static readonly int HardwareProfileJson_MaxLength = 4000;
    /// <summary>Auth Token最大长度。</summary>
    public static readonly int AuthToken_MaxLength = 64;
    /// <summary>备注最大长度。</summary>
    public static readonly int Remark_MaxLength = 256;

    /// <summary>成品序列号。</summary>
    public string ProductSn { get; set; } = string.Empty;

    /// <summary>安卓主板 SN。</summary>
    public string AndroidMainboardSn { get; set; } = string.Empty;

    /// <summary>脉诊主板 SN。</summary>
    public string PulseMainboardSn { get; set; } = string.Empty;

    /// <summary>产品 Id。</summary>
    public long ProductId { get; set; }

    /// <summary>产品单元 Id。</summary>
    public long? ProductUnitId { get; set; }

    /// <summary>生产入库单 Id。</summary>
    public long? StockInboundId { get; set; }

    /// <summary>硬件配置 JSON。</summary>
    public string HardwareProfileJson { get; set; } = "{}";

    /// <summary>是否已开通使用。</summary>
    public bool UsageEnabled { get; set; }

    /// <summary>开通使用时间。</summary>
    public DateTime? UsageEnabledAt { get; set; }

    /// <summary>销售出库单 Id。</summary>
    public long? StockOutboundId { get; set; }

    /// <summary>是否已激活。</summary>
    public bool Activated { get; set; }

    /// <summary>激活时间。</summary>
    public DateTime? ActivatedAt { get; set; }

    /// <summary>服务区域 Id。</summary>
    public long? ServiceRegionId { get; set; }

    /// <summary>Legacy B 端客户 Id（历史过渡，逐步由 CustomerId 替代）。</summary>
    public long? LegacyCustomerId { get; set; }

    /// <summary>商业客户 Id（→ md_customer）。</summary>
    public long? CustomerId { get; set; }

    /// <summary>设备状态。</summary>
    public int DeviceStatus { get; set; } = 1;

    /// <summary>设备登录令牌。</summary>
    public string AuthToken { get; set; } = string.Empty;

    /// <summary>备注。</summary>
    public string Remark { get; set; } = string.Empty;
}
