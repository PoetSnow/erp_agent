using Microsoft.AspNetCore.Http;
using NXAI.Manufacturing.Application.Contracts.Dtos;
using NXAI.Manufacturing.Application.Contracts.Interfaces;
using NXAI.Shared.WebApi.Routing;

namespace NXAI.Manufacturing.API.Controllers;

/// <summary>
/// 生产退料单 API（路由前缀：<c>/console/manufacturing/material-returns</c>）。
/// </summary>
/// <param name="service">退料应用服务。</param>
[Route($"{ApiSurfaces.ConsoleRoutePrefix}/manufacturing/[controller]")]
public sealed class MaterialReturnsController(IMaterialReturnService service) : ConsoleApiController
{
    /// <summary>分页查询生产退料单。</summary>
    /// <param name="input">分页、状态、工单筛选。</param>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<PageModelDto<MaterialReturnDto>>> GetPagedAsync([FromQuery] MaterialReturnSearchDto input)
        => await service.GetPagedAsync(input);

    /// <summary>按主键获取退料单详情（含明细行）。</summary>
    /// <param name="id">退料单主键。</param>
    [HttpGet("{id:long}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MaterialReturnDto>> GetAsync([FromRoute] long id)
    {
        var dto = await service.GetAsync(id);
        return dto is null ? NotFound() : dto;
    }

    /// <summary>创建草稿退料单。</summary>
    /// <param name="input">创建参数（工单、仓库、明细、SN）。</param>
    [HttpPost]
    [ProducesResponseType(typeof(IdDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<IdDto>> CreateAsync([FromBody] MaterialReturnCreationDto input)
        => CreatedResult(await service.CreateAsync(input));

    /// <summary>
    /// 退料过账：增加库存、SN 回库；与供应链库存同一事务（见 Application Contracts 模块 UoW）。
    /// </summary>
    /// <param name="id">退料单主键。</param>
    [HttpPost("{id:long}/post")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> PostAsync([FromRoute] long id)
        => Result(await service.PostAsync(id));
}
