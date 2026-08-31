using NXAI.MasterData.Application.Contracts.Dtos;

namespace NXAI.MasterData.Application.Contracts.Interfaces;

/// <summary>
/// 服务区域应用服务
/// </summary>
public interface IServiceRegionService : IAppService
{
    /// <summary>创建。</summary>
    Task<ServiceResult<IdDto>> CreateAsync(ServiceRegionCreationDto input);
    /// <summary>更新。</summary>
    Task<ServiceResult> UpdateAsync(long id, ServiceRegionUpdationDto input);
    /// <summary>删除。</summary>
    Task<ServiceResult> DeleteAsync(long[] ids);
    /// <summary>按主键获取。</summary>
    Task<ServiceRegionDto?> GetAsync(long id);
    /// <summary>获取默认且启用的服务区域。</summary>
    Task<ServiceRegionDto?> GetDefaultAsync();
    /// <summary>分页查询。</summary>
    Task<PageModelDto<ServiceRegionDto>> GetPagedAsync(SearchPagedDto input);
}
