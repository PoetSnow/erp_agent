using NXAI.Devices.Domain.Aggregates;
using NXAI.Devices.Domain.Repositories;

namespace NXAI.Devices.Infrastructure.Repositories;

internal sealed class DeviceRepository(IEfBasicRepository<Device> repo) : IDeviceRepository
{
    /// <inheritdoc />
    public Task<Device?> GetAsync(long id, CancellationToken cancellationToken = default) =>
        repo.GetAsync(id, cancellationToken: cancellationToken);

    /// <inheritdoc />
    public Task<Device?> GetForWriteAsync(long id, CancellationToken cancellationToken = default) =>
        repo.GetAsync(id, writeDb: true, cancellationToken: cancellationToken);

    /// <inheritdoc />
    public Task<Device?> GetByAuthTokenAsync(string token, CancellationToken cancellationToken = default) =>
        repo.Where(x => x.AuthToken == token).FirstOrDefaultAsync(cancellationToken);

    /// <inheritdoc />
    public Task<Device?> GetByMainboardSnPairAsync(string androidMainboardSn, string pulseMainboardSn, CancellationToken cancellationToken = default) =>
        repo.Where(x => x.AndroidMainboardSn == androidMainboardSn && x.PulseMainboardSn == pulseMainboardSn)
            .FirstOrDefaultAsync(cancellationToken);

    /// <inheritdoc />
    public Task<Device?> GetForWriteByProductSnAsync(string productSn, CancellationToken cancellationToken = default) =>
        repo.Where(x => x.ProductSn == productSn, writeDb: true, noTracking: false)
            .FirstOrDefaultAsync(cancellationToken);

    /// <inheritdoc />
    public Task<bool> ExistsByMainboardSnPairAsync(string androidMainboardSn, string pulseMainboardSn, CancellationToken cancellationToken = default) =>
        repo.AnyAsync(x => x.AndroidMainboardSn == androidMainboardSn && x.PulseMainboardSn == pulseMainboardSn, cancellationToken: cancellationToken);

    /// <inheritdoc />
    public Task<bool> ExistsByProductSnAsync(string productSn, CancellationToken cancellationToken = default) =>
        repo.AnyAsync(x => x.ProductSn == productSn, cancellationToken: cancellationToken);

    /// <inheritdoc />
    public Task InsertAsync(Device entity, CancellationToken cancellationToken = default) =>
        repo.InsertAsync(entity, cancellationToken);

    /// <inheritdoc />
    public Task UpdateAsync(Device entity, CancellationToken cancellationToken = default) =>
        repo.UpdateAsync(entity, cancellationToken);
}
