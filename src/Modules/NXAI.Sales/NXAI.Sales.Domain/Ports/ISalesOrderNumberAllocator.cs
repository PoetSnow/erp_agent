using NXAI.Sales.Domain.ValueObjects;

namespace NXAI.Sales.Domain.Ports;

/// <summary>
/// 销售单号分配 Port：Infrastructure 实现，含 DB 计数。
/// </summary>
public interface ISalesOrderNumberAllocator
{
    /// <summary>分配完整销售单号。</summary>
    Task<SalesOrderNumber> AllocateAsync(DateTime orderDate, CancellationToken cancellationToken = default);
}
