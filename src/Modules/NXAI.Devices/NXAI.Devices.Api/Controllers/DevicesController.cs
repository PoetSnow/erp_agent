using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using NXAI.Devices.Application;
using NXAI.Devices.Application.Contracts;
using NXAI.Shared.WebApi.Routing;

namespace NXAI.Devices.API.Controllers;

/// <summary>
/// 设备管理
/// </summary>
/// <param name="service"></param>
[Route($"{ApiSurfaces.DeviceRoutePrefix}/product")]
public sealed class DeviceProductController(IDeviceAuthService service) : DeviceApiController
{
    /// <summary>
    /// 获取设备配置
    /// </summary>
    /// <param name="androidDeviceSn"></param>
    /// <param name="pulseDeviceSn"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpGet]
    [ProducesResponseType(typeof(DeviceProductResultDto), StatusCodes.Status200OK)]
    [AllowAnonymous]
    public async Task<IActionResult> GetProductAsync(
        [FromQuery(Name = "android_device_sn")] string? androidDeviceSn,
        [FromQuery(Name = "pulse_device_sn")] string? pulseDeviceSn,
        CancellationToken cancellationToken)
    {
        var result = await service.GetProductAsync(androidDeviceSn ?? string.Empty, pulseDeviceSn ?? string.Empty, cancellationToken);
        if (!result.IsSuccess)
        {
            return result.ProblemDetails is not null ? Problem(result.ProblemDetails) : Problem();
        }

        if (!string.IsNullOrWhiteSpace(result.Content!.DeviceToken))
        {
            Response.Headers[DeviceTokenDefaults.HeaderName] = result.Content.DeviceToken;
        }

        return Ok(result.Content);
    }
}

[Route(ApiSurfaces.DeviceRoutePrefix)]
public sealed class DevicesController(IDeviceAuthService service, DeviceContext deviceContext) : DeviceApiController
{
    [HttpGet("me")]
    [ProducesResponseType(typeof(DeviceProductResultDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMeAsync(CancellationToken cancellationToken)
    {
        var profile = await service.GetProductByDeviceIdAsync(deviceContext.DeviceId, cancellationToken);
        return profile is null ? NotFound() : Ok(profile);
    }
}
