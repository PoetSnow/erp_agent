using Microsoft.AspNetCore.Http;
using NXAI.Customer.Application.Contracts.Dtos;
using NXAI.Customer.Application.Contracts.Interfaces;
using NXAI.Shared.WebApi.Routing;

namespace NXAI.Customer.API.Controllers;

/// <summary>
/// 调理模板解析（供 Python AI / 内网服务 HTTP 查询）。
/// </summary>
[Route($"{ApiSurfaces.InternalRoutePrefix}/regulation")]
public sealed class RegulationResolveController(IRegulationResolveService service) : InternalApiController
{
    /// <summary>
    /// 按设备 Id 解析生效调理模板（legacy_customer_id → Customer 专属 → Global 默认）。
    /// </summary>
    [HttpGet("resolve")]
    [ProducesResponseType(typeof(RegulationResolvedDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RegulationResolvedDto>> ResolveAsync(
        [FromQuery] long? deviceId,
        [FromQuery] long? legacyCustomerId,
        [FromQuery] long? deviceModelMaterialId,
        CancellationToken cancellationToken)
    {
        RegulationResolvedDto? result;
        if (deviceId is > 0)
        {
            result = await service.ResolveByDeviceIdAsync(deviceId.Value, cancellationToken);
        }
        else if (legacyCustomerId is > 0)
        {
            result = await service.ResolveByLegacyCustomerIdAsync(
                legacyCustomerId.Value,
                deviceModelMaterialId,
                cancellationToken);
        }
        else
        {
            return BadRequest(new { title = "Bad Request", detail = "deviceId 或 legacyCustomerId 至少提供一个" });
        }

        return result is null ? NotFound() : Ok(result);
    }
}
