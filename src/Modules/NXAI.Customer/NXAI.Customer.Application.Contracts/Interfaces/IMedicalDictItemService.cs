using NXAI.Customer.Application.Contracts.Dtos;

namespace NXAI.Customer.Application.Contracts.Interfaces;

/// <summary>
/// 医疗字典项应用服务
/// </summary>
public interface IMedicalDictItemService : IAppService
{
    /// <summary>
    /// 创建医疗字典项
    /// </summary>
    [OperateLog(LogName = "Create medical dictionary item")]
    Task<ServiceResult<IdDto>> CreateAsync(MedicalDictItemCreationDto input);

    /// <summary>
    /// 更新医疗字典项
    /// </summary>
    [OperateLog(LogName = "Update medical dictionary item")]
    Task<ServiceResult> UpdateAsync(long id, MedicalDictItemUpdationDto input);

    /// <summary>
    /// 删除医疗字典项
    /// </summary>
    [OperateLog(LogName = "Delete medical dictionary item")]
    Task<ServiceResult> DeleteAsync(long[] ids);

    /// <summary>
    /// 按主键获取医疗字典项
    /// </summary>
    Task<MedicalDictItemDto?> GetAsync(long id);

    /// <summary>
    /// 分页查询医疗字典项
    /// </summary>
    Task<PageModelDto<MedicalDictItemDto>> GetPagedAsync(MedicalDictItemSearchDto input);
}
