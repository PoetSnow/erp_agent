using Microsoft.AspNetCore.Http;
using NXAI.Shared.WebApi.Routing;

namespace NXAI.Customer.API.Controllers;

/// <summary>调理策略 v2（多维度 / 多模态）。</summary>
[Route($"{ApiSurfaces.ConsoleRoutePrefix}/customer/[controller]")]
public sealed class RegulationStrategiesController(
    IRegulationStrategyService service,
    IRegulationStrategyBundleService bundleService) : ConsoleApiController
{
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<IdDto>> CreateAsync([FromBody] RegulationStrategyCreationDto input)
        => CreatedResult(await service.CreateAsync(input));

    [HttpPut("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> UpdateAsync([FromRoute] long id, [FromBody] RegulationStrategyUpdationDto input)
        => Result(await service.UpdateAsync(id, input));

    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> DeleteAsync([FromBody] long[] ids)
        => Result(await service.DeleteAsync(ids));

    [HttpGet("{id:long}")]
    public async Task<ActionResult<RegulationStrategyDto>> GetAsync([FromRoute] long id)
    {
        var dto = await service.GetAsync(id);
        return dto is null ? NotFound() : dto;
    }

    [HttpGet]
    public async Task<ActionResult<PageModelDto<RegulationStrategyDto>>> GetPagedAsync([FromQuery] RegulationStrategySearchDto input)
        => await service.GetPagedAsync(input);

    [HttpGet("{id:long}/bundle")]
    public async Task<ActionResult<RegulationStrategyBundleDto>> GetBundleAsync([FromRoute] long id, CancellationToken cancellationToken)
    {
        var bundle = await bundleService.GetBundleAsync(id, cancellationToken);
        return bundle is null ? NotFound() : bundle;
    }

    [HttpPut("{id:long}/bundle")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> SaveBundleAsync(
        [FromRoute] long id,
        [FromBody] RegulationStrategyBundleSaveDto input,
        CancellationToken cancellationToken)
        => Result(await bundleService.SaveBundleAsync(id, input, cancellationToken));

    [HttpPost("{id:long}/publish")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> PublishAsync(
        [FromRoute] long id,
        [FromServices] IRegulationPublishService publishService,
        CancellationToken cancellationToken)
        => Result(await publishService.PublishStrategyAsync(id, cancellationToken));
}

/// <summary>调理匹配规则 CRUD（维度条件 → 命中行；矩阵编辑主要走策略 bundle 保存）。</summary>
[Route($"{ApiSurfaces.ConsoleRoutePrefix}/customer/[controller]")]
public sealed class RegulationMatchRulesController(IRegulationMatchRuleService service) : ConsoleApiController
{
    [HttpPost]
    public async Task<ActionResult<IdDto>> CreateAsync([FromBody] RegulationMatchRuleCreationDto input)
        => CreatedResult(await service.CreateAsync(input));

    [HttpPut("{id:long}")]
    public async Task<ActionResult> UpdateAsync([FromRoute] long id, [FromBody] RegulationMatchRuleUpdationDto input)
        => Result(await service.UpdateAsync(id, input));

    [HttpDelete]
    public async Task<ActionResult> DeleteAsync([FromBody] long[] ids)
        => Result(await service.DeleteAsync(ids));

    [HttpGet("{id:long}")]
    public async Task<ActionResult<RegulationMatchRuleDto>> GetAsync([FromRoute] long id)
    {
        var dto = await service.GetAsync(id);
        return dto is null ? NotFound() : dto;
    }

    [HttpGet]
    public async Task<ActionResult<PageModelDto<RegulationMatchRuleDto>>> GetPagedAsync([FromQuery] RegulationMatchRuleSearchDto input)
        => await service.GetPagedAsync(input);
}

/// <summary>调理规则输出 CRUD（理疗/食疗/产品格；矩阵编辑主要走策略 bundle 保存）。</summary>
[Route($"{ApiSurfaces.ConsoleRoutePrefix}/customer/[controller]")]
public sealed class RegulationRuleOutputsController(IRegulationRuleOutputService service) : ConsoleApiController
{
    [HttpPost]
    public async Task<ActionResult<IdDto>> CreateAsync([FromBody] RegulationRuleOutputCreationDto input)
        => CreatedResult(await service.CreateAsync(input));

    [HttpPut("{id:long}")]
    public async Task<ActionResult> UpdateAsync([FromRoute] long id, [FromBody] RegulationRuleOutputUpdationDto input)
        => Result(await service.UpdateAsync(id, input));

    [HttpDelete]
    public async Task<ActionResult> DeleteAsync([FromBody] long[] ids)
        => Result(await service.DeleteAsync(ids));

    [HttpGet("{id:long}")]
    public async Task<ActionResult<RegulationRuleOutputDto>> GetAsync([FromRoute] long id)
    {
        var dto = await service.GetAsync(id);
        return dto is null ? NotFound() : dto;
    }

    [HttpGet]
    public async Task<ActionResult<PageModelDto<RegulationRuleOutputDto>>> GetPagedAsync([FromQuery] RegulationRuleOutputSearchDto input)
        => await service.GetPagedAsync(input);
}
