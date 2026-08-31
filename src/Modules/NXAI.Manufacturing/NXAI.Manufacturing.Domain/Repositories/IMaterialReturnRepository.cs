using NXAI.Manufacturing.Domain.Aggregates;
using NXAI.Manufacturing.Domain.Entities;

namespace NXAI.Manufacturing.Domain.Repositories;

/// <summary>
/// 生产退料单聚合仓储：加载/持久化 <see cref="MaterialReturn"/> 及序列号子表。
/// </summary>
public interface IMaterialReturnRepository
{
    /// <summary>写库加载退料单（含明细行，用于过账/更新）。</summary>
    Task<MaterialReturn?> GetForWriteWithLinesAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>读库加载退料单（含明细行，用于详情）。</summary>
    Task<MaterialReturn?> GetWithLinesAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>插入新退料单（含 Lines / Serials 导航集合）。</summary>
    Task InsertAsync(MaterialReturn materialReturn, CancellationToken cancellationToken = default);

    /// <summary>更新退料单头（过账后状态变更）。</summary>
    Task UpdateAsync(MaterialReturn materialReturn, CancellationToken cancellationToken = default);

    /// <summary>按退料单 Id 加载全部序列号子表。</summary>
    Task<IReadOnlyList<MaterialReturnSerial>> GetSerialsByReturnIdAsync(
        long materialReturnId,
        CancellationToken cancellationToken = default);
}
