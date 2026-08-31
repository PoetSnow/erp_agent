using NXAI.Sales.Application.Contracts.Dtos;

namespace NXAI.Sales.Application.Contracts.Interfaces;

/// <summary>
/// 销售单履约读模型查询服务（Infrastructure 实现，映射为 Contracts DTO）。
/// </summary>
public interface ISalesFulfillmentQueryService
{
    /// <summary>按销售单 Id 查询履约 DTO；不存在或已删除时返回 null。</summary>
    Task<SalesOrderFulfillmentDto?> GetForFulfillmentAsync(long salesOrderId, CancellationToken cancellationToken = default);
}
