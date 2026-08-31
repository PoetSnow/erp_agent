using NXAI.SupplyChain.Domain.Aggregates;
using NXAI.SupplyChain.Domain.Entities;

namespace NXAI.SupplyChain.Domain.Repositories;

/// <summary>
/// 采购退货单聚合仓储。负责 <see cref="PurchaseReturn"/> 及其序列号子表的加载与持久化。
/// </summary>
public interface IPurchaseReturnRepository
{
    /// <summary>按主键加载采购退货单（含明细行），用于写库上下文。</summary>
    Task<PurchaseReturn?> GetForWriteWithLinesAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>按主键加载采购退货单（含明细行），只读查询。</summary>
    Task<PurchaseReturn?> GetWithLinesAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>插入新采购退货单聚合。</summary>
    Task InsertAsync(PurchaseReturn purchaseReturn, CancellationToken cancellationToken = default);

    /// <summary>更新已变更的采购退货单聚合。</summary>
    Task UpdateAsync(PurchaseReturn purchaseReturn, CancellationToken cancellationToken = default);

    /// <summary>查询指定退货单下的物料序列号列表。</summary>
    Task<IReadOnlyList<PurchaseReturnSerial>> GetSerialsByReturnIdAsync(long purchaseReturnId, CancellationToken cancellationToken = default);
}
