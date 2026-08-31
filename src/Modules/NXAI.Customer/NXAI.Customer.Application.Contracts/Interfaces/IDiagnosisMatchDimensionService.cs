using NXAI.Customer.Application.Contracts.Dtos;

namespace NXAI.Customer.Application.Contracts.Interfaces;

/// <summary>
/// 诊断匹配维度应用服务
/// </summary>
public interface IDiagnosisMatchDimensionService : IAppService
{
    /// <summary>
    /// 创建诊断匹配维度
    /// </summary>
    [OperateLog(LogName = "Create diagnosis match dimension")]
    Task<ServiceResult<IdDto>> CreateAsync(DiagnosisMatchDimensionCreationDto input);

    /// <summary>
    /// 更新诊断匹配维度
    /// </summary>
    [OperateLog(LogName = "Update diagnosis match dimension")]
    Task<ServiceResult> UpdateAsync(long id, DiagnosisMatchDimensionUpdationDto input);

    /// <summary>
    /// 删除诊断匹配维度
    /// </summary>
    [OperateLog(LogName = "Delete diagnosis match dimension")]
    Task<ServiceResult> DeleteAsync(long[] ids);

    /// <summary>
    /// 按主键获取诊断匹配维度
    /// </summary>
    Task<DiagnosisMatchDimensionDto?> GetAsync(long id);

    /// <summary>
    /// 分页查询诊断匹配维度
    /// </summary>
    Task<PageModelDto<DiagnosisMatchDimensionDto>> GetPagedAsync(SearchPagedDto input);
}
