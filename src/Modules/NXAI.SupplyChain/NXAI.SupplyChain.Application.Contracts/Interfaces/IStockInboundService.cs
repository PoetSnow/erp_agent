using NXAI.Infra.Repository.Interceptor;
using NXAI.SupplyChain.Application.Contracts.Dtos.StockInbound;

namespace NXAI.SupplyChain.Application.Contracts.Interfaces;

/// <summary>
/// 入库单应用服务
/// </summary>
public interface IStockInboundService : IAppService
{
    /// <summary>
    /// 创建采购入库单（草稿）
    /// </summary>
    [OperateLog(LogName = "创建采购入库单")]
    [UnitOfWork]
    Task<ServiceResult<IdDto>> CreatePurchaseInboundAsync(PurchaseInboundCreationDto input);

    /// <summary>
    /// 入库单过账
    /// </summary>
    [OperateLog(LogName = "采购入库过账")]
    [UnitOfWork]
    Task<ServiceResult> PostAsync(long stockInboundId);

    /// <summary>
    /// 生产入库过账（按产品 SN）
    /// </summary>
    [OperateLog(LogName = "生产入库过账")]
    [UnitOfWork]
    Task<ServiceResult> PostProductionAsync(long stockInboundId, ProductionInboundPostDto input);

    /// <summary>
    /// 分页查询入库单
    /// </summary>
    Task<PageModelDto<StockInboundDto>> GetPagedAsync(StockInboundSearchDto input);

    /// <summary>
    /// 获取入库单详情
    /// </summary>
    Task<StockInboundDto?> GetAsync(long stockInboundId);
}
