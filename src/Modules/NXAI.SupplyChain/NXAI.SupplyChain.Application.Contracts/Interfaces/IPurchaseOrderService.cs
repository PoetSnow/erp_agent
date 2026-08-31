using NXAI.Infra.Repository.Interceptor;
using NXAI.SupplyChain.Application.Contracts.Dtos.PurchaseOrder;

namespace NXAI.SupplyChain.Application.Contracts.Interfaces;

/// <summary>
/// 采购订单聚合应用服务（头 + 明细）
/// </summary>
public interface IPurchaseOrderService : IAppService
{
    /// <summary>
    /// 创建采购订单（含明细，支持物料/产品混合行）
    /// </summary>
    [OperateLog(LogName = "创建采购订单")]
    [UnitOfWork]
    Task<ServiceResult<IdDto>> CreateAsync(PurchaseOrderCreationDto input);

    /// <summary>
    /// 创建物料采购订单
    /// </summary>
    [OperateLog(LogName = "创建物料采购订单")]
    [UnitOfWork]
    Task<ServiceResult<IdDto>> CreateMaterialPurchaseAsync(MaterialPurchaseOrderCreationDto input);

    /// <summary>
    /// 创建成品采购订单
    /// </summary>
    [OperateLog(LogName = "创建成品采购订单")]
    [UnitOfWork]
    Task<ServiceResult<IdDto>> CreateProductPurchaseAsync(ProductPurchaseOrderCreationDto input);

    /// <summary>
    /// 向采购订单追加明细（仅草稿）
    /// </summary>
    [OperateLog(LogName = "追加采购订单明细")]
    [UnitOfWork]
    Task<ServiceResult<IdDto>> AddLineAsync(long purchaseOrderId, PurchaseOrderLineCreationDto input);

    /// <summary>
    /// 删除采购订单明细（仅草稿）
    /// </summary>
    [OperateLog(LogName = "删除采购订单明细")]
    [UnitOfWork]
    Task<ServiceResult> RemoveLineAsync(long purchaseOrderId, long lineId);

    /// <summary>
    /// 确认采购订单（草稿 → 已确认）
    /// </summary>
    [OperateLog(LogName = "确认采购订单")]
    [UnitOfWork]
    Task<ServiceResult> ConfirmAsync(long purchaseOrderId);

    /// <summary>
    /// 作废采购订单（草稿，或已确认且未收货）
    /// </summary>
    [OperateLog(LogName = "作废采购订单")]
    [UnitOfWork]
    Task<ServiceResult> CancelAsync(long purchaseOrderId);

    /// <summary>
    /// 分页查询采购订单
    /// </summary>
    Task<PageModelDto<PurchaseOrderDto>> GetPagedAsync(PurchaseOrderSearchDto input);

    /// <summary>
    /// 获取采购订单详情（含明细）
    /// </summary>
    Task<PurchaseOrderDto?> GetAsync(long purchaseOrderId);

    /// <summary>
    /// 按物料/产品比对各供应商历史采购价
    /// </summary>
    Task<PurchasePriceCompareResultDto> ComparePricesAsync(PurchasePriceCompareQueryDto input);
}
