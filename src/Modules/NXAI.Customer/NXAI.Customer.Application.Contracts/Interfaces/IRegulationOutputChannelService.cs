using NXAI.Customer.Application.Contracts.Dtos;

namespace NXAI.Customer.Application.Contracts.Interfaces;

/// <summary>
/// 调理推荐输出维度应用服务
/// </summary>
public interface IRegulationOutputChannelService : IAppService
{
    /// <summary>
    /// 创建输出维度
    /// </summary>
    [OperateLog(LogName = "Create regulation output channel")]
    Task<ServiceResult<IdDto>> CreateAsync(RegulationOutputChannelCreationDto input);

    /// <summary>
    /// 更新输出维度
    /// </summary>
    [OperateLog(LogName = "Update regulation output channel")]
    Task<ServiceResult> UpdateAsync(long id, RegulationOutputChannelUpdationDto input);

    /// <summary>
    /// 删除输出维度
    /// </summary>
    [OperateLog(LogName = "Delete regulation output channel")]
    Task<ServiceResult> DeleteAsync(long[] ids);

    /// <summary>
    /// 按主键获取输出维度
    /// </summary>
    Task<RegulationOutputChannelDto?> GetAsync(long id);

    /// <summary>
    /// 分页查询输出维度
    /// </summary>
    Task<PageModelDto<RegulationOutputChannelDto>> GetPagedAsync(RegulationOutputChannelSearchDto input);

    /// <summary>
    /// 解析客户可用输出维度（客户专属优先，否则平台默认）
    /// </summary>
    Task<List<RegulationOutputChannelDto>> GetResolvedForCustomerAsync(long? customerId);
}
