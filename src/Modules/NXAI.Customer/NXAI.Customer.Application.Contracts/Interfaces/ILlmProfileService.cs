using NXAI.Customer.Application.Contracts.Dtos;

namespace NXAI.Customer.Application.Contracts.Interfaces;

public interface ILlmProfileService : IAppService
{
    [OperateLog(LogName = "Create llm profile")]
    Task<ServiceResult<IdDto>> CreateAsync(LlmProfileCreationDto input);

    [OperateLog(LogName = "Update llm profile")]
    Task<ServiceResult> UpdateAsync(long id, LlmProfileUpdationDto input);

    [OperateLog(LogName = "Delete llm profile")]
    Task<ServiceResult> DeleteAsync(long[] ids);

    Task<LlmProfileDto?> GetAsync(long id);
    Task<PageModelDto<LlmProfileDto>> GetPagedAsync(LlmProfileSearchDto input);
    Task<List<LlmProfileDto>> ListEnabledAsync();

    Task<LlmPlatformConfigDto> GetPlatformConfigAsync();

    [OperateLog(LogName = "Set llm platform default")]
    Task<ServiceResult> SetPlatformConfigAsync(LlmPlatformConfigSetDto input);

    Task<PageModelDto<LlmCustomerBindingDto>> GetBindingsPagedAsync(LlmCustomerBindingSearchDto input);

    [OperateLog(LogName = "Bind customer llm")]
    Task<ServiceResult<IdDto>> BindCustomerAsync(LlmCustomerBindingCreationDto input);

    [OperateLog(LogName = "Revoke customer llm")]
    Task<ServiceResult> RevokeBindingAsync(long id);

    Task<LlmEffectiveDto> GetEffectiveAsync(long? customerId);
}
