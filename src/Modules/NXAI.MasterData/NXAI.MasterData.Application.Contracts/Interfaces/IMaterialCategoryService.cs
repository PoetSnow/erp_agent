using NXAI.MasterData.Application.Contracts.Dtos;

namespace NXAI.MasterData.Application.Contracts.Interfaces;

/// <summary>
/// 物料分类应用服务
/// </summary>
public interface IMaterialCategoryService : IAppService
{
    /// <summary>
    /// 创建物料分类
    /// </summary>
    [OperateLog(LogName = "Create material category")]
    Task<ServiceResult<IdDto>> CreateAsync(MaterialCategoryCreationDto input);

    /// <summary>
    /// 更新物料分类
    /// </summary>
    [OperateLog(LogName = "Update material category")]
    Task<ServiceResult> UpdateAsync(long id, MaterialCategoryUpdationDto input);

    /// <summary>
    /// 删除物料分类
    /// </summary>
    [OperateLog(LogName = "Delete material category")]
    Task<ServiceResult> DeleteAsync(long[] ids);

    /// <summary>
    /// 按主键获取物料分类
    /// </summary>
    Task<MaterialCategoryDto?> GetAsync(long id);

    /// <summary>
    /// 分页查询物料分类
    /// </summary>
    Task<PageModelDto<MaterialCategoryDto>> GetPagedAsync(SearchPagedDto input);
}
