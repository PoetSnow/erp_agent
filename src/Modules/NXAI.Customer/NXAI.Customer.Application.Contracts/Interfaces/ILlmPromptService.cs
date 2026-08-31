using NXAI.Customer.Application.Contracts.Dtos;

namespace NXAI.Customer.Application.Contracts.Interfaces;

public interface ILlmPromptService : IAppService
{
    Task<ServiceResult<IdDto>> CreateAsync(LlmPromptCreationDto input);
    Task<ServiceResult> UpdateAsync(long id, LlmPromptUpdationDto input);
    Task<ServiceResult> DeleteAsync(long[] ids);
    Task<LlmPromptDto?> GetAsync(long id);
    Task<PageModelDto<LlmPromptDto>> GetPagedAsync(LlmPromptSearchDto input);
    Task<List<LlmPromptDto>> ListEnabledAsync();

    Task<LlmPromptPlatformDefaultDto> GetPlatformDefaultAsync();
    Task<ServiceResult> SetPlatformDefaultAsync(LlmPromptPlatformDefaultSetDto input);

    Task<PageModelDto<LlmPromptCustomerBindingDto>> GetBindingsPagedAsync(LlmPromptCustomerBindingSearchDto input);
    Task<ServiceResult<IdDto>> BindCustomerAsync(LlmPromptCustomerBindingCreationDto input);
    Task<ServiceResult> RevokeBindingAsync(long id);

    Task<LlmPromptEffectiveDto> GetEffectiveAsync(long? customerId);
}

/// <summary>发布调理快照时解析生效提示词（客户绑定 → 平台默认）。</summary>
public interface ILlmPromptSnapshotResolver
{
    Task<RegulationSnapshotLlmPromptDto?> ResolveForSnapshotAsync(long? customerId, CancellationToken cancellationToken = default);
}
