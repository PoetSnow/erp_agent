namespace NXAI.Devices.Application.Contracts.Dtos;

/// <summary>
/// 设备侧调理模板解析上下文。
/// </summary>
public class DeviceRegulationContextDto
{
    public long DeviceId { get; set; }

    /// <summary>商业客户 Id（优先 customerid，兼容 legacycustomerid）。</summary>
    public long? CustomerId { get; set; }

    [Obsolete("Use CustomerId")]
    public long? LegacyCustomerId { get; set; }

    /// <summary>设备型号物料 Id（可选，当前设备档案未持久化时可空）。</summary>
    public long? DeviceModelMaterialId { get; set; }
}
