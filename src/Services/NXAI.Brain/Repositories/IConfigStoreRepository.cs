using NXAI.Brain.Application.Aggregates;
using NXAI.Brain.Application.Contracts;

namespace NXAI.Brain.Application.Repositories;

public interface IConfigStoreRepository
{
    Task<AiConfigPushReceipt?> FindReceiptByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken = default);

    Task<AiRegulationSnapshot?> FindSnapshotBySnapshotIdAsync(string snapshotId, CancellationToken cancellationToken = default);

    Task<AiRegulationActiveIndex?> FindActiveIndexAsync(
        string tenantId,
        int scopeType,
        long? legacyCustomerId,
        long? ownerUserId,
        long? deviceModelMaterialId,
        CancellationToken cancellationToken = default);

    Task AcceptRegulationSnapshotAsync(
        RegulationSnapshotPayloadDto payload,
        string payloadJson,
        string sourceHost,
        CancellationToken cancellationToken = default);

    Task UpsertDeviceRegistryAsync(DeviceRegistryUpsertDto input, string sourceHost, CancellationToken cancellationToken = default);

    Task UpsertLlmProfileAsync(LlmProfileUpsertDto input, string sourceHost, CancellationToken cancellationToken = default);

    Task<AiDeviceRegistry?> GetDeviceRegistryAsync(long deviceId, CancellationToken cancellationToken = default);

    Task<RegulationSnapshotPayloadDto?> GetSnapshotPayloadByIdAsync(string snapshotId, CancellationToken cancellationToken = default);
}
