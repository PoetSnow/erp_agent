using NXAI.Devices.Application.Contracts;
using NXAI.Devices.Domain.Aggregates;
using NXAI.Devices.Domain.Repositories;
using NXAI.Infra.Redis.Caching;

namespace NXAI.Devices.Application.AppServices;

public sealed class DeviceSessionStore(
    ICacheProvider cacheProvider,
    IDeviceRepository deviceRepo)
{
    public string BuildTokenCacheKey(string token) => $"{DeviceTokenDefaults.CacheKeyPrefix}{token}";

    public Task SetSessionAsync(string token, DeviceSessionCacheDto session, CancellationToken cancellationToken = default) =>
        cacheProvider.SetAsync(BuildTokenCacheKey(token), session, DeviceTokenDefaults.SessionTtl);

    public async Task<DeviceSessionCacheDto?> GetSessionAsync(string token, CancellationToken cancellationToken = default)
    {
        var cached = await cacheProvider.GetAsync<DeviceSessionCacheDto>(BuildTokenCacheKey(token));
        if (cached.HasValue)
        {
            return cached.Value;
        }

        var device = await deviceRepo.GetByAuthTokenAsync(token, cancellationToken);
        if (device is null)
        {
            return null;
        }

        var session = MapSession(device);
        await SetSessionAsync(token, session, cancellationToken);
        return session;
    }

    public Task RemoveSessionAsync(string token, CancellationToken cancellationToken = default) =>
        cacheProvider.RemoveAsync(BuildTokenCacheKey(token));

    internal static DeviceSessionCacheDto MapSession(Device device) => new()
    {
        DeviceId = device.Id,
        ProductSn = device.ProductSn,
        AndroidMainboardSn = device.AndroidMainboardSn,
        PulseMainboardSn = device.PulseMainboardSn,
        ProductId = device.ProductId,
        HardwareProfileJson = device.HardwareProfileJson,
        UsageEnabled = device.UsageEnabled,
        Activated = device.Activated,
        ServiceRegionId = device.ServiceRegionId,
        LegacyCustomerId = device.LegacyCustomerId,
        DeviceStatus = device.DeviceStatus,
    };
}
