using Microsoft.AspNetCore.Http;
using NXAI.Shared.WebApi.Routing;

namespace NXAI.MasterData.API.Controllers;

/// <summary>
/// 算法 Provider 管理
/// </summary>
[Route($"{ApiSurfaces.ConsoleRoutePrefix}/master-data/[controller]")]
public sealed class AlgorithmProvidersController(IAlgorithmProviderService service) : ConsoleApiController
{
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<IdDto>> CreateAsync([FromBody] AlgorithmProviderCreationDto input)
        => CreatedResult(await service.CreateAsync(input));

    [HttpPut("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> UpdateAsync([FromRoute] long id, [FromBody] AlgorithmProviderUpdationDto input)
        => Result(await service.UpdateAsync(id, input));

    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> DeleteAsync([FromBody] long[] ids)
        => Result(await service.DeleteAsync(ids));

    [HttpGet("{id:long}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AlgorithmProviderDto>> GetAsync([FromRoute] long id)
    {
        var dto = await service.GetAsync(id);
        return dto is null ? NotFound() : dto;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<PageModelDto<AlgorithmProviderDto>>> GetPagedAsync([FromQuery] SearchPagedDto input)
        => await service.GetPagedAsync(input);
}
