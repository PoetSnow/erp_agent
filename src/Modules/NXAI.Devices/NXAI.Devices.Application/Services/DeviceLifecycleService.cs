using NXAI.Devices.Application.Contracts;
using NXAI.Devices.Domain.Aggregates;
using NXAI.Devices.Domain.Repositories;

namespace NXAI.Devices.Application.AppServices;

public sealed class DeviceLifecycleService(
    IDeviceRepository deviceRepo,
    DeviceSessionStore sessionStore,
    ICustomerReader customerReader) : AbstractAppService, IDeviceLifecycleService
{
    /// <inheritdoc />
    public async Task RegisterFromProductionInboundAsync(
        ProductionDeviceRegistrationDto input,
        CancellationToken cancellationToken = default)
    {
        await RegisterFromProductionInboundBatchAsync([input], cancellationToken);
    }

    /// <inheritdoc />
    public async Task RegisterFromProductionInboundBatchAsync(
        IReadOnlyList<ProductionDeviceRegistrationDto> inputs,
        CancellationToken cancellationToken = default)
    {
        if (inputs.Count == 0)
        {
            return;
        }

        foreach (var input in inputs)
        {
            var android = input.AndroidMainboardSn.Trim();
            var pulse = input.PulseMainboardSn.Trim();
            var productSn = input.ProductSn.Trim();

            if (await deviceRepo.ExistsByMainboardSnPairAsync(android, pulse, cancellationToken))
            {
                throw new InvalidOperationException("该主板组合已注册设备档案");
            }

            if (!string.IsNullOrWhiteSpace(productSn) && await deviceRepo.ExistsByProductSnAsync(productSn, cancellationToken))
            {
                throw new InvalidOperationException($"成品 SN[{productSn}]已注册设备档案");
            }

            await deviceRepo.InsertAsync(new Device
            {
                Id = IdGenerater.GetNextId(),
                ProductSn = productSn,
                AndroidMainboardSn = android,
                PulseMainboardSn = pulse,
                ProductId = input.ProductId,
                ProductUnitId = input.ProductUnitId,
                StockInboundId = input.StockInboundId,
                HardwareProfileJson = string.IsNullOrWhiteSpace(input.HardwareProfileJson) ? "{}" : input.HardwareProfileJson,
                UsageEnabled = false,
                Activated = false,
                DeviceStatus = (int)DeviceStatus.Normal,
            }, cancellationToken);
        }
    }

    /// <inheritdoc />
    public async Task EnableUsageFromSalesOutboundAsync(
        SalesOutboundDeviceSyncDto input,
        CancellationToken cancellationToken = default)
    {
        if (input.ProductSerialNos.Count == 0)
        {
            return;
        }

        var now = DateTime.Now;
        foreach (var serialNo in input.ProductSerialNos
                     .Select(x => x.Trim())
                     .Where(x => !string.IsNullOrWhiteSpace(x))
                     .Distinct(StringComparer.OrdinalIgnoreCase))
        {
            var device = await deviceRepo.GetForWriteByProductSnAsync(serialNo, cancellationToken);
            if (device is null)
            {
                continue;
            }

            device.UsageEnabled = true;
            device.UsageEnabledAt = now;
            device.StockOutboundId = input.StockOutboundId;
            if (input.ServiceRegionId.HasValue)
            {
                device.ServiceRegionId = input.ServiceRegionId;
            }

            if (input.CustomerId is > 0)
            {
                device.CustomerId = input.CustomerId;
                device.LegacyCustomerId = input.CustomerId;
            }

            await deviceRepo.UpdateAsync(device, cancellationToken);

            if (!string.IsNullOrWhiteSpace(device.AuthToken))
            {
                await sessionStore.SetSessionAsync(device.AuthToken, DeviceSessionStore.MapSession(device), cancellationToken);
            }
        }
    }

    /// <inheritdoc />
    public async Task<ServiceResult> BindLegacyCustomerAsync(
        long deviceId,
        LegacyCustomerBindDto input,
        CancellationToken cancellationToken = default)
    {
        if (input.LegacyCustomerId <= 0)
        {
            return Problem(HttpStatusCode.BadRequest, "客户 Id 无效");
        }

        if (!await customerReader.ExistsAsync(input.LegacyCustomerId, cancellationToken))
        {
            return Problem(HttpStatusCode.BadRequest, "历史客户不存在");
        }

        var device = await deviceRepo.GetForWriteAsync(deviceId, cancellationToken);
        if (device is null)
        {
            return Problem(HttpStatusCode.NotFound, "设备不存在");
        }

        device.LegacyCustomerId = input.LegacyCustomerId;
        device.CustomerId = input.LegacyCustomerId;
        await deviceRepo.UpdateAsync(device, cancellationToken);

        if (!string.IsNullOrWhiteSpace(device.AuthToken))
        {
            await sessionStore.SetSessionAsync(device.AuthToken, DeviceSessionStore.MapSession(device), cancellationToken);
        }

        return ServiceResult();
    }
}
