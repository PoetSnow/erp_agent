using NXAI.SupplyChain.Domain.ValueObjects;

namespace NXAI.SupplyChain.Domain.Ports;

/// <summary>
/// 采购单号分配 Port：Infrastructure 实现，含 DB 日序号计数。
/// </summary>
public interface IPurchaseOrderNumberAllocator
{
    /// <summary>分配指定订单日期的日序号。</summary>
    Task<int> AllocateDailySequenceAsync(DateTime orderDate, CancellationToken cancellationToken = default);

    /// <summary>分配完整采购单号。</summary>
    Task<PurchaseOrderNumber> AllocateAsync(DateTime orderDate, CancellationToken cancellationToken = default);
}
