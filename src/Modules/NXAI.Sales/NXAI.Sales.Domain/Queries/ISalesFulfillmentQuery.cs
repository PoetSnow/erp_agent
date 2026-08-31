using NXAI.Sales.Domain.Models;

namespace NXAI.Sales.Domain.Queries;

/// <summary>
/// 销售单履约读模型查询。供 Infrastructure 组装跨模块出库所需快照，Application 不直接查 EF。
/// </summary>
public interface ISalesFulfillmentQuery
{
    /// <summary>按销售单 Id 加载履约读模型；不存在或已删除时返回 null。</summary>
    Task<SalesOrderFulfillmentReadModel?> GetAsync(long salesOrderId, CancellationToken cancellationToken = default);
}
