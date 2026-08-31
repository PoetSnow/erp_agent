using NXAI.MasterData.Application.Contracts.Dtos;

namespace NXAI.MasterData.Application.Contracts.Interfaces;

/// <summary>
/// 仓库应用服务
/// </summary>
public interface IWarehouseService : IAppService
{
    /// <summary>
    /// 创建仓库
    /// </summary>
    [OperateLog(LogName = "Create warehouse")]
    Task<ServiceResult<IdDto>> CreateAsync(WarehouseCreationDto input);

    /// <summary>
    /// 更新仓库
    /// </summary>
    [OperateLog(LogName = "Update warehouse")]
    Task<ServiceResult> UpdateAsync(long id, WarehouseUpdationDto input);

    /// <summary>
    /// 删除仓库
    /// </summary>
    [OperateLog(LogName = "Delete warehouse")]
    Task<ServiceResult> DeleteAsync(long[] ids);

    /// <summary>
    /// 按主键获取仓库
    /// </summary>
    Task<WarehouseDto?> GetAsync(long id);

    /// <summary>
    /// 分页查询仓库
    /// </summary>
    Task<PageModelDto<WarehouseDto>> GetPagedAsync(SearchPagedDto input);
}
