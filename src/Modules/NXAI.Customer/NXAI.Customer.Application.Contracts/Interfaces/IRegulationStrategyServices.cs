namespace NXAI.Customer.Application.Contracts.Interfaces;

using NXAI.Customer.Application.Contracts.Dtos;

public interface IRegulationStrategyService : IAppService
{
    Task<ServiceResult<IdDto>> CreateAsync(RegulationStrategyCreationDto input);
    Task<ServiceResult> UpdateAsync(long id, RegulationStrategyUpdationDto input);
    Task<ServiceResult> DeleteAsync(long[] ids);
    Task<RegulationStrategyDto?> GetAsync(long id);
    Task<PageModelDto<RegulationStrategyDto>> GetPagedAsync(RegulationStrategySearchDto input);
}

public interface IRegulationStrategyBundleService : IAppService
{
    Task<RegulationStrategyBundleDto?> GetBundleAsync(long strategyId, CancellationToken cancellationToken = default);
    Task<ServiceResult> SaveBundleAsync(long strategyId, RegulationStrategyBundleSaveDto input, CancellationToken cancellationToken = default);
}

public interface IRegulationMatchRuleService : IAppService
{
    Task<ServiceResult<IdDto>> CreateAsync(RegulationMatchRuleCreationDto input);
    Task<ServiceResult> UpdateAsync(long id, RegulationMatchRuleUpdationDto input);
    Task<ServiceResult> DeleteAsync(long[] ids);
    Task<RegulationMatchRuleDto?> GetAsync(long id);
    Task<PageModelDto<RegulationMatchRuleDto>> GetPagedAsync(RegulationMatchRuleSearchDto input);
}

public interface IRegulationRuleOutputService : IAppService
{
    Task<ServiceResult<IdDto>> CreateAsync(RegulationRuleOutputCreationDto input);
    Task<ServiceResult> UpdateAsync(long id, RegulationRuleOutputUpdationDto input);
    Task<ServiceResult> DeleteAsync(long[] ids);
    Task<RegulationRuleOutputDto?> GetAsync(long id);
    Task<PageModelDto<RegulationRuleOutputDto>> GetPagedAsync(RegulationRuleOutputSearchDto input);
}
