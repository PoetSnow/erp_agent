using NXAI.SupplyChain.Domain.ValueObjects;

namespace NXAI.SupplyChain.Domain.Ports;

/// <summary>
/// 采购退货单号分配 Port：Infrastructure 实现，含 DB 计数。
/// </summary>
public interface IPurchaseReturnNumberAllocator
{
    /// <summary>分配完整采购退货单号。</summary>
    Task<PurchaseReturnNumber> AllocateAsync(DateTime returnDate, CancellationToken cancellationToken = default);
}
