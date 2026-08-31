using Microsoft.AspNetCore.Http;
using NXAI.Shared.WebApi.Routing;

namespace NXAI.Customer.API.Controllers;

/// <summary>调理推荐收费包 SKU 管理</summary>
[Route($"{ApiSurfaces.ConsoleRoutePrefix}/customer/[controller]")]
public sealed class RegulationEntitlementSkusController(IRegulationEntitlementSkuService service) : ConsoleApiController
{
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<IdDto>> CreateAsync([FromBody] RegulationEntitlementSkuCreationDto input)
        => CreatedResult(await service.CreateAsync(input));

    [HttpPut("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> UpdateAsync([FromRoute] long id, [FromBody] RegulationEntitlementSkuUpdationDto input)
        => Result(await service.UpdateAsync(id, input));

    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> DeleteAsync([FromBody] long[] ids)
        => Result(await service.DeleteAsync(ids));

    [HttpGet("{id:long}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RegulationEntitlementSkuDto>> GetAsync([FromRoute] long id)
    {
        var dto = await service.GetAsync(id);
        return dto is null ? NotFound() : dto;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<PageModelDto<RegulationEntitlementSkuDto>>> GetPagedAsync([FromQuery] RegulationEntitlementSkuSearchDto input)
        => await service.GetPagedAsync(input);

    [HttpGet("enabled")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<RegulationEntitlementSkuDto>>> ListEnabledAsync()
        => await service.ListEnabledAsync();

    [HttpGet("enabled/customer")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<RegulationEntitlementSkuDto>>> ListEnabledForCustomerAsync()
        => await service.ListEnabledForCustomerAsync();

    [HttpGet("enabled/platform")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<RegulationEntitlementSkuDto>>> ListEnabledForPlatformAsync()
        => await service.ListEnabledForPlatformAsync();

    [HttpGet("platform-config")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<RegulationEntitlementPlatformConfigDto>> GetPlatformConfigAsync()
        => await service.GetPlatformConfigAsync();

    [HttpPut("platform-config")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> SetPlatformConfigAsync([FromBody] RegulationEntitlementPlatformConfigSaveDto input)
        => Result(await service.SetPlatformDefaultSkuAsync(input));
}

/// <summary>调理推荐权益订单（Console 手动开单）</summary>
[Route($"{ApiSurfaces.ConsoleRoutePrefix}/customer/[controller]")]
public sealed class RegulationEntitlementOrdersController(IRegulationEntitlementOrderService service) : ConsoleApiController
{
    [HttpPost("manual")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<IdDto>> CreateManualAsync([FromBody] RegulationEntitlementOrderManualCreationDto input)
        => CreatedResult(await service.CreateManualOrderAsync(input));

    [HttpGet("{id:long}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RegulationEntitlementOrderDto>> GetAsync([FromRoute] long id)
    {
        var dto = await service.GetAsync(id);
        return dto is null ? NotFound() : dto;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<PageModelDto<RegulationEntitlementOrderDto>>> GetPagedAsync([FromQuery] RegulationEntitlementOrderSearchDto input)
        => await service.GetPagedAsync(input);
}

/// <summary>调理推荐权益授予</summary>
[Route($"{ApiSurfaces.ConsoleRoutePrefix}/customer/[controller]")]
public sealed class RegulationEntitlementGrantsController(IRegulationEntitlementGrantService service) : ConsoleApiController
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<PageModelDto<RegulationEntitlementGrantDto>>> GetPagedAsync([FromQuery] RegulationEntitlementGrantSearchDto input)
        => await service.GetPagedAsync(input);

    [HttpGet("effective/{customerId:long}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<RegulationEntitlementEffectiveDto>> GetEffectiveAsync([FromRoute] long customerId)
        => await service.GetEffectiveForCustomerAsync(customerId);

    [HttpGet("effective/platform")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<RegulationEntitlementEffectiveDto>> GetPlatformEffectiveAsync()
        => await service.GetEffectiveForPlatformAsync();

    [HttpPost("{id:long}/revoke")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> RevokeAsync([FromRoute] long id, [FromBody] RegulationEntitlementGrantRevokeDto input)
        => Result(await service.RevokeAsync(id, input));
}
