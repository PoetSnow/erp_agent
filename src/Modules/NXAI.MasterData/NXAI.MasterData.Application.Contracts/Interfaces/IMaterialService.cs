using NXAI.MasterData.Application.Contracts.Dtos;

namespace NXAI.MasterData.Application.Contracts.Interfaces;

/// <summary>
/// 物料应用服务
/// </summary>
public interface IMaterialService : IAppService
{
    /// <summary>
    /// 创建物料
    /// </summary>
    [OperateLog(LogName = "Create material")]
    Task<ServiceResult<IdDto>> CreateAsync(MaterialCreationDto input);

    /// <summary>
    /// 更新物料
    /// </summary>
    [OperateLog(LogName = "Update material")]
    Task<ServiceResult> UpdateAsync(long id, MaterialUpdationDto input);

    /// <summary>
    /// 删除物料
    /// </summary>
    [OperateLog(LogName = "Delete material")]
    Task<ServiceResult> DeleteAsync(long[] ids);

    /// <summary>
    /// 按主键获取物料
    /// </summary>
    Task<MaterialDto?> GetAsync(long id);

    /// <summary>
    /// 分页查询物料
    /// </summary>
    Task<PageModelDto<MaterialDto>> GetPagedAsync(SearchPagedDto input);
}
