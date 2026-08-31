namespace NXAI.SupplyChain.Application.Contracts.Interfaces;

/// <summary>
/// 销售出库查询应用服务（跨模块只读查询）。
/// </summary>
public interface ISalesOutboundQueryService : IAppService
{
    /// <summary>
    /// 是否存在未作废的销售出库单（草稿或过账）。
    /// </summary>
    Task<bool> HasActiveOutboundForSalesOrderAsync(long salesOrderId);
}
