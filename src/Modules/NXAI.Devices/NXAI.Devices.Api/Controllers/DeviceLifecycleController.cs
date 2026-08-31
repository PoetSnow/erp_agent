using Microsoft.AspNetCore.Http;
using NXAI.Shared.WebApi.Routing;

namespace NXAI.Devices.API.Controllers;

/// <summary>
/// Console：设备生命周期（Legacy 客户绑定等）
/// </summary>
[Route($"{ApiSurfaces.ConsoleRoutePrefix}/devices/lifecycle")]
public sealed class DeviceLifecycleController(IDeviceLifecycleService service) : ConsoleApiController
{
    /// <summary>
    /// 绑定 Legacy B 端客户到设备
    /// </summary>
    [HttpPut("{deviceId:long}/legacy-customer")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> BindLegacyCustomerAsync(
        [FromRoute] long deviceId,
        [FromBody] LegacyCustomerBindDto input,
        CancellationToken cancellationToken)
        => Result(await service.BindLegacyCustomerAsync(deviceId, input, cancellationToken));
}
