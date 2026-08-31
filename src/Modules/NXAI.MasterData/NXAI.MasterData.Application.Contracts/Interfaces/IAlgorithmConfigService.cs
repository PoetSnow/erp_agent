using NXAI.MasterData.Application.Contracts.Dtos;
using NXAI.MasterData.Application.Contracts.Enums;

namespace NXAI.MasterData.Application.Contracts.Interfaces;

/// <summary>
/// 算法切换配置应用服务
/// </summary>
public interface IAlgorithmConfigService : IAppService
{
    /// <summary>创建。</summary>
    Task<ServiceResult<IdDto>> CreateAsync(AlgorithmConfigCreationDto input);
    /// <summary>更新。</summary>
    Task<ServiceResult> UpdateAsync(long id, AlgorithmConfigUpdationDto input);
    /// <summary>删除。</summary>
    Task<ServiceResult> DeleteAsync(long[] ids);
    /// <summary>按主键获取。</summary>
    Task<AlgorithmConfigDto?> GetAsync(long id);
    /// <summary>分页查询。</summary>
    Task<PageModelDto<AlgorithmConfigDto>> GetPagedAsync(AlgorithmConfigSearchDto input);

    /// <summary>按服务区域 + 模态获取当前 Active 配置。</summary>
    Task<AlgorithmConfigDto?> GetActiveByRegionAndModalityAsync(long serviceRegionId, AlgorithmModality modality);
}
