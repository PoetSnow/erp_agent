using NXAI.Manufacturing.Domain.Models;

namespace NXAI.Manufacturing.Domain.Ports;

/// <summary>
/// 产品主数据读 Port：从外域读取生产成品引用快照。
/// </summary>
public interface IProductReader
{
    /// <summary>按主键获取产品引用快照。</summary>
    Task<ProductRef?> GetAsync(long productId, CancellationToken cancellationToken = default);
}
