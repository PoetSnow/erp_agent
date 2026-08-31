using NXAI.Devices.Domain.Aggregates;

namespace NXAI.Devices.Domain.Repositories;

/// <summary>
/// 设备聚合仓储。Application 通过本接口加载/持久化 <see cref="Device"/>，不直接依赖 EF。
/// </summary>
public interface IDeviceRepository
{
    /// <summary>按主键加载设备，只读查询。</summary>
    Task<Device?> GetAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>按主键加载设备，用于写库上下文（可跟踪）。</summary>
    Task<Device?> GetForWriteAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>按登录令牌加载设备，只读查询。</summary>
    Task<Device?> GetByAuthTokenAsync(string token, CancellationToken cancellationToken = default);

    /// <summary>按主板 SN 组合加载设备，只读查询。</summary>
    Task<Device?> GetByMainboardSnPairAsync(string androidMainboardSn, string pulseMainboardSn, CancellationToken cancellationToken = default);

    /// <summary>按成品 SN 加载设备，用于写库上下文（可跟踪）。</summary>
    Task<Device?> GetForWriteByProductSnAsync(string productSn, CancellationToken cancellationToken = default);

    /// <summary>检查主板 SN 组合是否已注册。</summary>
    Task<bool> ExistsByMainboardSnPairAsync(string androidMainboardSn, string pulseMainboardSn, CancellationToken cancellationToken = default);

    /// <summary>检查成品 SN 是否已注册。</summary>
    Task<bool> ExistsByProductSnAsync(string productSn, CancellationToken cancellationToken = default);

    /// <summary>插入新设备。</summary>
    Task InsertAsync(Device entity, CancellationToken cancellationToken = default);

    /// <summary>更新已变更的设备。</summary>
    Task UpdateAsync(Device entity, CancellationToken cancellationToken = default);
}
