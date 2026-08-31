using NXAI.MasterData.Application.Contracts.Dtos;

namespace NXAI.MasterData.Application.Contracts.Interfaces;

/// <summary>
/// 供应商应用服务
/// </summary>
public interface ISupplierService : IAppService
{
    /// <summary>
    /// 创建供应商
    /// </summary>
    [OperateLog(LogName = "Create supplier")]
    Task<ServiceResult<IdDto>> CreateAsync(SupplierCreationDto input);

    /// <summary>
    /// 更新供应商
    /// </summary>
    [OperateLog(LogName = "Update supplier")]
    Task<ServiceResult> UpdateAsync(long id, SupplierUpdationDto input);

    /// <summary>
    /// 删除供应商
    /// </summary>
    [OperateLog(LogName = "Delete supplier")]
    Task<ServiceResult> DeleteAsync(long[] ids);

    /// <summary>
    /// 按主键获取供应商
    /// </summary>
    Task<SupplierDto?> GetAsync(long id);

    /// <summary>
    /// 分页查询供应商
    /// </summary>
    Task<PageModelDto<SupplierDto>> GetPagedAsync(SearchPagedDto input);
}
