using NXAI.Infra.Repository;
using NXAI.Infra.Repository.Interceptor;
using NXAI.SupplyChain.Application.Contracts.Dtos.StockOutbound;

namespace NXAI.SupplyChain.Application.Contracts.Interfaces;

/// <summary>
/// 出库单应用服务（销售出库）
/// </summary>
public interface IStockOutboundService : IAppService
{
    /// <summary>
    /// 创建销售出库单（草稿）
    /// </summary>
    [OperateLog(LogName = "创建销售出库单")]
    [UnitOfWork]
    Task<ServiceResult<IdDto>> CreateSalesOutboundAsync(SalesOutboundCreationDto input);

    /// <summary>
    /// 出库单过账（扣减库存并同步发货信息）
    /// </summary>
    [OperateLog(LogName = "销售出库过账")]
    [UnitOfWork(ModuleScope = ModuleUnitOfWorkScope.SupplyChainWithSalesAndDevices)]
    Task<ServiceResult> PostAsync(long stockOutboundId);

    /// <summary>
    /// 作废销售出库单（仅草稿）
    /// </summary>
    [OperateLog(LogName = "作废销售出库单")]
    [UnitOfWork]
    Task<ServiceResult> VoidAsync(long stockOutboundId);

    /// <summary>
    /// 分页查询出库单
    /// </summary>
    Task<PageModelDto<StockOutboundDto>> GetPagedAsync(StockOutboundSearchDto input);

    /// <summary>
    /// 获取出库单详情（含明细与序列号）
    /// </summary>
    Task<StockOutboundDto?> GetAsync(long stockOutboundId);

    /// <summary>
    /// 获取销售订单的出库履约快照（用于创建出库单）
    /// </summary>
    Task<StockOutboundFulfillmentDto?> GetFulfillmentAsync(long salesOrderId);
}
