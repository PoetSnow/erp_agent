using Microsoft.Extensions.Logging;
using NXAI.Brain.Application.Contracts;
using NXAI.Brain.Application.Repositories;

namespace NXAI.Brain.Application.Services;

/// <summary>
/// 接收 DeviceRegistry upsert。
/// </summary>
public sealed class DeviceRegistryReceiveService(
    IConfigStoreRepository repository,
    ILogger<DeviceRegistryReceiveService> logger)
{
    public async Task<(ConfigReceiveResponseDto Response, int HttpStatus)> UpsertAsync(
        DeviceRegistryUpsertDto input,
        string sourceHost,
        CancellationToken cancellationToken = default)
    {
        if (input.DeviceId <= 0)
        {
            return (new ConfigReceiveResponseDto
            {
                Status = "rejected",
                Message = "deviceId 无效",
            }, 400);
        }

        if (string.IsNullOrWhiteSpace(input.TenantId))
        {
            return (new ConfigReceiveResponseDto
            {
                Status = "rejected",
                Message = "tenantId 不能为空",
            }, 400);
        }

        await repository.UpsertDeviceRegistryAsync(input, sourceHost, cancellationToken);

        logger.LogInformation(
            "Upserted device registry DeviceId={DeviceId} TenantId={TenantId} CustomerId={CustomerId}",
            input.DeviceId,
            input.TenantId,
            input.LegacyCustomerId);

        return (new ConfigReceiveResponseDto
        {
            Status = "accepted",
            SnapshotId = input.DeviceId.ToString(),
            Message = "DeviceRegistry 已更新",
        }, 200);
    }
}
