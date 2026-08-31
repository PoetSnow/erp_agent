using NXAI.MasterData.Application.Contracts.Dtos;

namespace NXAI.MasterData.Application.Contracts.Interfaces;

/// <summary>
/// 算法 Provider 应用服务
/// </summary>
public interface IAlgorithmProviderService : IAppService
{
    /// <summary>创建。</summary>
    Task<ServiceResult<IdDto>> CreateAsync(AlgorithmProviderCreationDto input);
    /// <summary>更新。</summary>
    Task<ServiceResult> UpdateAsync(long id, AlgorithmProviderUpdationDto input);
    /// <summary>删除。</summary>
    Task<ServiceResult> DeleteAsync(long[] ids);
    /// <summary>按主键获取。</summary>
    Task<AlgorithmProviderDto?> GetAsync(long id);
    /// <summary>分页查询。</summary>
    Task<PageModelDto<AlgorithmProviderDto>> GetPagedAsync(SearchPagedDto input);
}
