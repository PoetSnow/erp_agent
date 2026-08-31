using NXAI.SupplyChain.Domain.Models;

namespace NXAI.SupplyChain.Domain.Ports;

/// <summary>
/// 供应商主数据读 Port：从外域读取供应商引用快照，供供应链校验与展示。
/// </summary>
public interface ISupplierReader
{
    /// <summary>按主键获取供应商引用快照。</summary>
    Task<SupplierRef?> GetAsync(long supplierId, CancellationToken cancellationToken = default);

    /// <summary>按主键批量获取供应商引用快照。</summary>
    Task<IReadOnlyDictionary<long, SupplierRef>> GetManyAsync(
        IEnumerable<long> supplierIds,
        CancellationToken cancellationToken = default);
}
