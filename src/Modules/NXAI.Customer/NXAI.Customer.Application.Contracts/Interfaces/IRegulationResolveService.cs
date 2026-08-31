using NXAI.Customer.Application.Contracts.Dtos;

namespace NXAI.Customer.Application.Contracts.Interfaces;

/// <summary>
/// 按 Legacy 规则解析生效调理模板（Customer 专属 → Global 默认）。
/// </summary>
public interface IRegulationResolveService : IAppService
{
    /// <summary>按设备 Id 解析（读取 dev_device.legacy_customer_id）。</summary>
    Task<RegulationResolvedDto?> ResolveByDeviceIdAsync(long deviceId, CancellationToken cancellationToken = default);

    /// <summary>按 Legacy 客户 Id 解析。</summary>
    Task<RegulationResolvedDto?> ResolveByLegacyCustomerIdAsync(
        long legacyCustomerId,
        long? deviceModelMaterialId = null,
        CancellationToken cancellationToken = default);
}
