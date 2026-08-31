using NXAI.SupplyChain.Domain.Models;

namespace NXAI.SupplyChain.Domain.Ports;

/// <summary>
/// 计量单位主数据读 Port：从外域读取单位引用快照。
/// </summary>
public interface IUnitReader
{
    /// <summary>按主键获取计量单位引用快照。</summary>
    Task<UnitRef?> GetAsync(long unitId, CancellationToken cancellationToken = default);
}
