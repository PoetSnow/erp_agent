using NXAI.Customer.Application.Contracts.Dtos;

namespace NXAI.Customer.Application.Contracts.Interfaces;

public interface ITenantRegulationPublishOutboxWriter
{
    Task<long> EnqueueAsync(
        RegulationSnapshotPayloadDto payload,
        long templateId,
        CancellationToken cancellationToken = default);
}
