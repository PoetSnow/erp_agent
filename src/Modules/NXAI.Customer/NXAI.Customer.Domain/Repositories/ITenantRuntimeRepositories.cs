using NXAI.Customer.Domain.Aggregates.Tenant;

namespace NXAI.Customer.Domain.Repositories;

public interface ITenantRuntimeConfigRepository
{
    Task<TenantRuntimeConfig?> GetCurrentAsync(CancellationToken cancellationToken = default);
}

public interface ITenantAlgorithmSnapshotRepository
{
    Task<TenantAlgorithmSnapshot?> GetActiveByModalityAsync(
        long customerId,
        int modality,
        CancellationToken cancellationToken = default);
}

public interface ITenantRegulationPublishOutboxRepository
{
    Task InsertAsync(TenantRegulationPublishOutbox entity, CancellationToken cancellationToken = default);

    Task UpdateAsync(TenantRegulationPublishOutbox entity, CancellationToken cancellationToken = default);

    Task<TenantRegulationPublishOutbox?> GetAsync(long id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TenantRegulationPublishOutbox>> ListPendingAsync(
        int take,
        CancellationToken cancellationToken = default);
}
