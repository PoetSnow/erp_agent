using Microsoft.AspNetCore.Http;
using NXAI.Shared.WebApi.Routing;

namespace NXAI.Customer.API.Controllers;

/// <summary>LLM 模型目录 / 平台默认 / 客户绑定</summary>
[Route($"{ApiSurfaces.ConsoleRoutePrefix}/customer/[controller]")]
public sealed class LlmProfilesController(ILlmProfileService service) : ConsoleApiController
{
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<IdDto>> CreateAsync([FromBody] LlmProfileCreationDto input)
        => CreatedResult(await service.CreateAsync(input));

    [HttpPut("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> UpdateAsync([FromRoute] long id, [FromBody] LlmProfileUpdationDto input)
        => Result(await service.UpdateAsync(id, input));

    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> DeleteAsync([FromBody] long[] ids)
        => Result(await service.DeleteAsync(ids));

    [HttpGet("{id:long}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LlmProfileDto>> GetAsync([FromRoute] long id)
    {
        var dto = await service.GetAsync(id);
        return dto is null ? NotFound() : dto;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<PageModelDto<LlmProfileDto>>> GetPagedAsync([FromQuery] LlmProfileSearchDto input)
        => await service.GetPagedAsync(input);

    [HttpGet("enabled")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<LlmProfileDto>>> ListEnabledAsync()
        => await service.ListEnabledAsync();

    [HttpGet("platform-config")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<LlmPlatformConfigDto>> GetPlatformConfigAsync()
        => await service.GetPlatformConfigAsync();

    [HttpPut("platform-config")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> SetPlatformConfigAsync([FromBody] LlmPlatformConfigSetDto input)
        => Result(await service.SetPlatformConfigAsync(input));

    [HttpGet("bindings")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<PageModelDto<LlmCustomerBindingDto>>> GetBindingsPagedAsync([FromQuery] LlmCustomerBindingSearchDto input)
        => await service.GetBindingsPagedAsync(input);

    [HttpPost("bindings")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<IdDto>> BindCustomerAsync([FromBody] LlmCustomerBindingCreationDto input)
        => CreatedResult(await service.BindCustomerAsync(input));

    [HttpPost("bindings/{id:long}/revoke")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> RevokeBindingAsync([FromRoute] long id)
        => Result(await service.RevokeBindingAsync(id));

    [HttpGet("effective")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<LlmEffectiveDto>> GetEffectiveAsync([FromQuery] long? customerId)
        => await service.GetEffectiveAsync(customerId);
}
