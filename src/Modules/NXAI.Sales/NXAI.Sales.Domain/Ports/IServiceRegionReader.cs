using NXAI.Sales.Domain.Models;

namespace NXAI.Sales.Domain.Ports;

/// <summary>
/// 服务区域主数据读 Port：从外域读取服务区域引用快照。
/// </summary>
public interface IServiceRegionReader
{
    /// <summary>按主键获取服务区域引用快照。</summary>
    Task<ServiceRegionRef?> GetAsync(long serviceRegionId, CancellationToken cancellationToken = default);
}
