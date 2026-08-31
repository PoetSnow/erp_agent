using Microsoft.AspNetCore.Http;
using NXAI.Shared.WebApi.Routing;

namespace NXAI.Customer.API.Controllers;

/// <summary>
/// 调理推荐输出维度管理（平台按客户配置矩阵列：理疗/食疗/产品等）
/// </summary>
[Route($"{ApiSurfaces.ConsoleRoutePrefix}/customer/[controller]")]
public sealed class RegulationOutputChannelsController(IRegulationOutputChannelService service) : ConsoleApiController
{
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<IdDto>> CreateAsync([FromBody] RegulationOutputChannelCreationDto input)
        => CreatedResult(await service.CreateAsync(input));

    [HttpPut("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> UpdateAsync([FromRoute] long id, [FromBody] RegulationOutputChannelUpdationDto input)
        => Result(await service.UpdateAsync(id, input));

    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> DeleteAsync([FromBody] long[] ids)
        => Result(await service.DeleteAsync(ids));

    [HttpGet("{id:long}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RegulationOutputChannelDto>> GetAsync([FromRoute] long id)
    {
        var dto = await service.GetAsync(id);
        return dto is null ? NotFound() : dto;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<PageModelDto<RegulationOutputChannelDto>>> GetPagedAsync([FromQuery] RegulationOutputChannelSearchDto input)
        => await service.GetPagedAsync(input);

    /// <summary>
    /// 解析指定客户可用的输出维度（有客户专属配置则用专属，否则用平台默认）
    /// </summary>
    [HttpGet("resolved")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<RegulationOutputChannelDto>>> GetResolvedAsync([FromQuery] long? customerId)
        => await service.GetResolvedForCustomerAsync(customerId);
}
