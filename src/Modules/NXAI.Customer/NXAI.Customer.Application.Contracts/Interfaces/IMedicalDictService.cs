using NXAI.Customer.Application.Contracts.Dtos;

namespace NXAI.Customer.Application.Contracts.Interfaces;

/// <summary>
/// 医疗字典应用服务
/// </summary>
public interface IMedicalDictService : IAppService
{
    /// <summary>
    /// 创建医疗字典
    /// </summary>
    [OperateLog(LogName = "Create medical dictionary")]
    Task<ServiceResult<IdDto>> CreateAsync(MedicalDictCreationDto input);

    /// <summary>
    /// 更新医疗字典
    /// </summary>
    [OperateLog(LogName = "Update medical dictionary")]
    Task<ServiceResult> UpdateAsync(long id, MedicalDictUpdationDto input);

    /// <summary>
    /// 删除医疗字典
    /// </summary>
    [OperateLog(LogName = "Delete medical dictionary")]
    Task<ServiceResult> DeleteAsync(long[] ids);

    /// <summary>
    /// 按主键获取医疗字典
    /// </summary>
    Task<MedicalDictDto?> GetAsync(long id);

    /// <summary>
    /// 分页查询医疗字典
    /// </summary>
    Task<PageModelDto<MedicalDictDto>> GetPagedAsync(MedicalDictSearchDto input);
}
