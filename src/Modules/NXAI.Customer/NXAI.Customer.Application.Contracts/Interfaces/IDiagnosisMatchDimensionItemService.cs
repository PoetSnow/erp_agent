using NXAI.Customer.Application.Contracts.Dtos;

namespace NXAI.Customer.Application.Contracts.Interfaces;

/// <summary>
/// 诊断匹配维度子项应用服务
/// </summary>
public interface IDiagnosisMatchDimensionItemService : IAppService
{
    /// <summary>
    /// 创建诊断匹配维度子项
    /// </summary>
    [OperateLog(LogName = "Create diagnosis match dimension item")]
    Task<ServiceResult<IdDto>> CreateAsync(DiagnosisMatchDimensionItemCreationDto input);

    /// <summary>
    /// 更新诊断匹配维度子项
    /// </summary>
    [OperateLog(LogName = "Update diagnosis match dimension item")]
    Task<ServiceResult> UpdateAsync(long id, DiagnosisMatchDimensionItemUpdationDto input);

    /// <summary>
    /// 删除诊断匹配维度子项
    /// </summary>
    [OperateLog(LogName = "Delete diagnosis match dimension item")]
    Task<ServiceResult> DeleteAsync(long[] ids);

    /// <summary>
    /// 按主键获取诊断匹配维度子项
    /// </summary>
    Task<DiagnosisMatchDimensionItemDto?> GetAsync(long id);

    /// <summary>
    /// 分页查询诊断匹配维度子项
    /// </summary>
    Task<PageModelDto<DiagnosisMatchDimensionItemDto>> GetPagedAsync(DiagnosisMatchDimensionItemSearchDto input);
}
