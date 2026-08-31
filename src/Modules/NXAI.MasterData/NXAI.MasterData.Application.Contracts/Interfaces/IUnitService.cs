using NXAI.MasterData.Application.Contracts.Dtos;

namespace NXAI.MasterData.Application.Contracts.Interfaces;

/// <summary>
/// 计量单位应用服务
/// </summary>
public interface IUnitService : IAppService
{
    /// <summary>
    /// 创建计量单位
    /// </summary>
    [OperateLog(LogName = "Create unit")]
    Task<ServiceResult<IdDto>> CreateAsync(UnitCreationDto input);

    /// <summary>
    /// 更新计量单位
    /// </summary>
    [OperateLog(LogName = "Update unit")]
    Task<ServiceResult> UpdateAsync(long id, UnitUpdationDto input);

    /// <summary>
    /// 删除计量单位
    /// </summary>
    [OperateLog(LogName = "Delete unit")]
    Task<ServiceResult> DeleteAsync(long[] ids);

    /// <summary>
    /// 按主键获取计量单位
    /// </summary>
    Task<UnitDto?> GetAsync(long id);

    /// <summary>
    /// 分页查询计量单位
    /// </summary>
    Task<PageModelDto<UnitDto>> GetPagedAsync(SearchPagedDto input);
}
