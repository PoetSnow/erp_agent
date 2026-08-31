using NXAI.Customer.Application.Contracts.Dtos;

namespace NXAI.Customer.Application.Contracts.Interfaces;

/// <summary>调理推荐收费包 SKU</summary>
public interface IRegulationEntitlementSkuService : IAppService
{
    [OperateLog(LogName = "Create regulation entitlement sku")]
    Task<ServiceResult<IdDto>> CreateAsync(RegulationEntitlementSkuCreationDto input);

    [OperateLog(LogName = "Update regulation entitlement sku")]
    Task<ServiceResult> UpdateAsync(long id, RegulationEntitlementSkuUpdationDto input);

    [OperateLog(LogName = "Delete regulation entitlement sku")]
    Task<ServiceResult> DeleteAsync(long[] ids);

    Task<RegulationEntitlementSkuDto?> GetAsync(long id);
    Task<PageModelDto<RegulationEntitlementSkuDto>> GetPagedAsync(RegulationEntitlementSkuSearchDto input);
    Task<List<RegulationEntitlementSkuDto>> ListEnabledAsync();
    Task<List<RegulationEntitlementSkuDto>> ListEnabledForCustomerAsync();
    Task<List<RegulationEntitlementSkuDto>> ListEnabledForPlatformAsync();
    Task<RegulationEntitlementPlatformConfigDto> GetPlatformConfigAsync();
    Task<ServiceResult> SetPlatformDefaultSkuAsync(RegulationEntitlementPlatformConfigSaveDto input);
}

/// <summary>调理推荐权益订单（Console 手动开单）</summary>
public interface IRegulationEntitlementOrderService : IAppService
{
    [OperateLog(LogName = "Create regulation entitlement order")]
    Task<ServiceResult<IdDto>> CreateManualOrderAsync(RegulationEntitlementOrderManualCreationDto input);

    Task<RegulationEntitlementOrderDto?> GetAsync(long id);
    Task<PageModelDto<RegulationEntitlementOrderDto>> GetPagedAsync(RegulationEntitlementOrderSearchDto input);
}

/// <summary>调理推荐权益授予</summary>
public interface IRegulationEntitlementGrantService : IAppService
{
    [OperateLog(LogName = "Revoke regulation entitlement grant")]
    Task<ServiceResult> RevokeAsync(long id, RegulationEntitlementGrantRevokeDto input);

    Task<PageModelDto<RegulationEntitlementGrantDto>> GetPagedAsync(RegulationEntitlementGrantSearchDto input);
    Task<RegulationEntitlementEffectiveDto> GetEffectiveForCustomerAsync(long customerId);
    Task<RegulationEntitlementEffectiveDto> GetEffectiveForPlatformAsync();
}
