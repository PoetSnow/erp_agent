using NXAI.MasterData.Application.Contracts.Dtos;

namespace NXAI.MasterData.Application.Contracts.Interfaces;

/// <summary>
/// ASR API 配置应用服务
/// </summary>
public interface IAsrConfigService : IAppService
{
    /// <summary>创建。</summary>
    Task<ServiceResult<IdDto>> CreateAsync(AsrConfigCreationDto input);
    /// <summary>更新。</summary>
    Task<ServiceResult> UpdateAsync(long id, AsrConfigUpdationDto input);
    /// <summary>删除。</summary>
    Task<ServiceResult> DeleteAsync(long[] ids);
    /// <summary>按主键获取。</summary>
    Task<AsrConfigDto?> GetAsync(long id);
    /// <summary>分页查询。</summary>
    Task<PageModelDto<AsrConfigDto>> GetPagedAsync(AsrConfigSearchDto input);
}
