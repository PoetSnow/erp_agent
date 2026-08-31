namespace NXAI.Devices.Application.Contracts.Dtos;

/// <summary>
/// 绑定 Legacy B 端客户到设备。
/// </summary>
public class LegacyCustomerBindDto
{
    /// <summary>历史客户 Id（md_customer.id）。</summary>
    public long LegacyCustomerId { get; set; }
}
