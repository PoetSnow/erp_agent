using NXAI.Devices.Application.AppServices;
using NXAI.Devices.Application.Contracts;
using NXAI.Devices.Domain.Aggregates;
using NXAI.Devices.Domain.Models;
using NXAI.Devices.Domain.Ports;
using NXAI.Devices.Domain.Repositories;

namespace NXAI.Devices.Application.Services;

public sealed class DeviceAuthService(
    IDeviceRepository deviceRepo,
    IServiceRegionReader serviceRegionReader,
    DeviceSessionStore sessionStore,
    DeviceActivationSceneTokenizer activationSceneTokenizer) : AbstractAppService, IDeviceAuthService
{
    public async Task<ServiceResult<DeviceAuthenticatedProductDto>> GetProductAsync(
        string androidDeviceSn,
        string pulseDeviceSn,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(androidDeviceSn) || string.IsNullOrWhiteSpace(pulseDeviceSn))
        {
            return Problem(HttpStatusCode.BadRequest, "android_device_sn 与 pulse_device_sn 均不能为空");
        }

        var android = androidDeviceSn.Trim();
        var pulse = pulseDeviceSn.Trim();
        var device = await deviceRepo.GetByMainboardSnPairAsync(android, pulse, cancellationToken);
        if (device is null)
        {
            return Problem(HttpStatusCode.NotFound, "设备不存在，请确认主板 SN 是否正确");
        }

        if (device.DeviceStatus == (int)DeviceStatus.Suspended)
        {
            return Problem(HttpStatusCode.Forbidden, "设备已冻结");
        }

        if (!device.UsageEnabled)
        {
            return Problem(HttpStatusCode.Forbidden, "设备尚未开通使用，请联系经销商完成出库");
        }

        var token = Guid.NewGuid().ToString("N");
        if (!string.IsNullOrWhiteSpace(device.AuthToken))
        {
            await sessionStore.RemoveSessionAsync(device.AuthToken, cancellationToken);
        }

        var writable = await deviceRepo.GetForWriteAsync(device.Id, cancellationToken);
        if (writable is null)
        {
            return Problem(HttpStatusCode.NotFound, "设备不存在，请确认主板 SN 是否正确");
        }

        writable.AuthToken = token;
        await deviceRepo.UpdateAsync(writable, cancellationToken);
        await sessionStore.SetSessionAsync(token, DeviceSessionStore.MapSession(writable), cancellationToken);

        var product = await BuildProductResultAsync(writable, cancellationToken);
        product.DeviceToken = token;
        return product;
    }

    public async Task<DeviceProductResultDto?> GetProductByDeviceIdAsync(
        long deviceId,
        CancellationToken cancellationToken = default)
    {
        var device = await deviceRepo.GetAsync(deviceId, cancellationToken);
        if (device is null)
        {
            return null;
        }

        return await BuildProductResultAsync(device, cancellationToken);
    }

    private async Task<DeviceAuthenticatedProductDto> BuildProductResultAsync(
        Device device,
        CancellationToken cancellationToken)
    {
        var region = await ResolveServiceRegionAsync(device.ServiceRegionId, cancellationToken);
        var hardware = DeviceHardwareProfileParser.Parse(device.HardwareProfileJson);
        var (phone, email) = ServiceRegionUiProfileParser.Parse(region?.AppUiProfile);
        var activationUrl = device.Activated
            ? null
            : DeviceActivationDefaults.BuildActivationUrl(
                region?.PortalBaseUrl ?? string.Empty,
                device.Id,
                device.ProductSn);

        return new DeviceAuthenticatedProductDto
        {
            ProductSn = device.ProductSn,
            AndroidDeviceSn = device.AndroidMainboardSn,
            PulseDeviceSn = device.PulseMainboardSn,
            ApiAddress = NormalizeApiAddress(region?.ApiBaseUrl ?? string.Empty),
            Region = region?.Name ?? string.Empty,
            Market = region?.Code ?? string.Empty,
            Status = MapLegacyStatus(device),
            ActivateScene = activationSceneTokenizer.Create(device.Id, device.ProductSn),
            ActivateUrl = activationUrl,
            Phone = phone,
            Email = email,
            IsVoice = hardware.MicrophoneSupported || hardware.SpeakerSupported ? 1 : 0,
            IsShowBattery = hardware.BatteryMonitorSupported ? 1 : 0,
        };
    }

    private async Task<ServiceRegionBootstrap?> ResolveServiceRegionAsync(
        long? serviceRegionId,
        CancellationToken cancellationToken)
    {
        if (serviceRegionId.HasValue)
        {
            var region = await serviceRegionReader.GetByIdAsync(serviceRegionId.Value, cancellationToken);
            if (region is not null)
            {
                return region;
            }
        }

        return await serviceRegionReader.GetDefaultAsync(cancellationToken);
    }

    internal static int MapLegacyStatus(Device device)
    {
        if (device.DeviceStatus == (int)DeviceStatus.Suspended)
        {
            return 9;
        }

        if (!device.UsageEnabled)
        {
            return 0;
        }

        if (!device.Activated)
        {
            return 1;
        }

        return 2;
    }

    private static string NormalizeApiAddress(string apiBaseUrl)
    {
        if (string.IsNullOrWhiteSpace(apiBaseUrl))
        {
            return string.Empty;
        }

        return apiBaseUrl.EndsWith('/') ? apiBaseUrl : $"{apiBaseUrl.TrimEnd('/')}/";
    }
}
