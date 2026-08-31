using NXAI.Infra.Repository.Interceptor;
using NXAI.SupplyChain.Application.Contracts.Dtos.PurchaseReturn;

namespace NXAI.SupplyChain.Application.Contracts.Interfaces;

/// <summary>
/// 采购退货单应用服务
/// </summary>
public interface IPurchaseReturnService : IAppService
{
    /// <summary>
    /// 创建采购退货单（草稿）
    /// </summary>
    [OperateLog(LogName = "创建采购退货单")]
    [UnitOfWork]
    Task<ServiceResult<IdDto>> CreateAsync(PurchaseReturnCreationDto input);

    /// <summary>
    /// 采购退货过账（扣减库存并回写采购订单）
    /// </summary>
    [OperateLog(LogName = "采购退货过账")]
    [UnitOfWork]
    Task<ServiceResult> PostAsync(long purchaseReturnId);

    /// <summary>
    /// 分页查询采购退货单
    /// </summary>
    Task<PageModelDto<PurchaseReturnDto>> GetPagedAsync(PurchaseReturnSearchDto input);

    /// <summary>
    /// 获取采购退货单详情
    /// </summary>
    Task<PurchaseReturnDto?> GetAsync(long purchaseReturnId);
}
