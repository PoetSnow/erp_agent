using Microsoft.EntityFrameworkCore;
using NXAI.Customer.Domain.Aggregates.Tenant;
using NXAI.Customer.Domain.Repositories;
using NXAI.Customer.Infrastructure.Persistence;
using NXAI.Infra.Repository.EfCore;

namespace NXAI.Customer.Infrastructure.Repositories;

internal sealed class TenantRuntimeConfigRepository(CustomerDbContext db) : ITenantRuntimeConfigRepository
{
    public async Task<TenantRuntimeConfig?> GetCurrentAsync(CancellationToken cancellationToken = default) =>
        await db.Set<TenantRuntimeConfig>()
            .AsNoTracking()
            .Where(x => x.Status == 1)
            .OrderByDescending(x => x.ProvisionVersion)
            .FirstOrDefaultAsync(cancellationToken);
}

internal sealed class TenantAlgorithmSnapshotRepository(CustomerDbContext db) : ITenantAlgorithmSnapshotRepository
{
    public async Task<TenantAlgorithmSnapshot?> GetActiveByModalityAsync(
        long customerId,
        int modality,
        CancellationToken cancellationToken = default) =>
        await db.Set<TenantAlgorithmSnapshot>()
            .AsNoTracking()
            .Where(x => x.CustomerId == customerId && x.Modality == modality && x.IsActive)
            .OrderByDescending(x => x.ProvisionVersion)
            .FirstOrDefaultAsync(cancellationToken);
}

internal sealed class TenantRegulationPublishOutboxRepository(CustomerDbContext db)
    : ITenantRegulationPublishOutboxRepository
{
    public async Task InsertAsync(TenantRegulationPublishOutbox entity, CancellationToken cancellationToken = default)
    {
        db.Set<TenantRegulationPublishOutbox>().Add(entity);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(TenantRegulationPublishOutbox entity, CancellationToken cancellationToken = default)
    {
        db.Set<TenantRegulationPublishOutbox>().Update(entity);
        await db.SaveChangesAsync(cancellationToken);
    }

    public Task<TenantRegulationPublishOutbox?> GetAsync(long id, CancellationToken cancellationToken = default) =>
        db.Set<TenantRegulationPublishOutbox>()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<IReadOnlyList<TenantRegulationPublishOutbox>> ListPendingAsync(
        int take,
        CancellationToken cancellationToken = default) =>
        await db.Set<TenantRegulationPublishOutbox>()
            .Where(x => x.PushStatus == TenantRegulationPublishStatus.Pending
                        || x.PushStatus == TenantRegulationPublishStatus.Retrying)
            .Where(x => x.NextRetryTime == null || x.NextRetryTime <= DateTime.UtcNow)
            .OrderBy(x => x.CreateTime)
            .Take(take)
            .ToListAsync(cancellationToken);
}
