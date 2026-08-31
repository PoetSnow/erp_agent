using NXAI.SupplyChain.Domain.Models;

namespace NXAI.SupplyChain.Domain.Ports;

/// <summary>
/// 产品主数据读 Port：从外域读取产品引用快照。
/// </summary>
public interface IProductReader
{
    /// <summary>按主键获取产品引用快照。</summary>
    Task<ProductRef?> GetAsync(long productId, CancellationToken cancellationToken = default);

    /// <summary>批量按主键获取产品引用快照。</summary>
    Task<IReadOnlyDictionary<long, ProductRef>> GetManyAsync(
        IReadOnlyCollection<long> productIds,
        CancellationToken cancellationToken = default);
}
