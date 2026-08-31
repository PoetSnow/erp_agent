using Microsoft.AspNetCore.Http;
using NXAI.Shared.WebApi.Routing;

namespace NXAI.Customer.API.Controllers;

/// <summary>LLM 提示词目录（营业域）/ 平台默认 / 客户绑定</summary>
[Route($"{ApiSurfaces.ConsoleRoutePrefix}/customer/[controller]")]
public sealed class LlmPromptsController(ILlmPromptService service) : ConsoleApiController
{
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<IdDto>> CreateAsync([FromBody] LlmPromptCreationDto input)
        => CreatedResult(await service.CreateAsync(input));

    [HttpPut("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> UpdateAsync([FromRoute] long id, [FromBody] LlmPromptUpdationDto input)
        => Result(await service.UpdateAsync(id, input));

    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> DeleteAsync([FromBody] long[] ids)
        => Result(await service.DeleteAsync(ids));

    [HttpGet("{id:long}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LlmPromptDto>> GetAsync([FromRoute] long id)
    {
        var dto = await service.GetAsync(id);
        return dto is null ? NotFound() : dto;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<PageModelDto<LlmPromptDto>>> GetPagedAsync([FromQuery] LlmPromptSearchDto input)
        => await service.GetPagedAsync(input);

    [HttpGet("enabled")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<LlmPromptDto>>> ListEnabledAsync()
        => await service.ListEnabledAsync();

    [HttpGet("platform-default")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<LlmPromptPlatformDefaultDto>> GetPlatformDefaultAsync()
        => await service.GetPlatformDefaultAsync();

    [HttpPut("platform-default")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> SetPlatformDefaultAsync([FromBody] LlmPromptPlatformDefaultSetDto input)
        => Result(await service.SetPlatformDefaultAsync(input));

    [HttpGet("bindings")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<PageModelDto<LlmPromptCustomerBindingDto>>> GetBindingsPagedAsync(
        [FromQuery] LlmPromptCustomerBindingSearchDto input)
        => await service.GetBindingsPagedAsync(input);

    [HttpPost("bindings")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<IdDto>> BindCustomerAsync([FromBody] LlmPromptCustomerBindingCreationDto input)
        => CreatedResult(await service.BindCustomerAsync(input));

    [HttpPost("bindings/{id:long}/revoke")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> RevokeBindingAsync([FromRoute] long id)
        => Result(await service.RevokeBindingAsync(id));

    [HttpGet("effective")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<LlmPromptEffectiveDto>> GetEffectiveAsync([FromQuery] long? customerId)
        => await service.GetEffectiveAsync(customerId);
}
