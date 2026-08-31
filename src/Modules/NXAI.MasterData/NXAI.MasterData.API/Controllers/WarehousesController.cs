using Microsoft.AspNetCore.Http;
using NXAI.Shared.WebApi.Routing;

namespace NXAI.MasterData.API.Controllers;

/// <summary>
/// 仓库管理
/// </summary>
[Route($"{ApiSurfaces.ConsoleRoutePrefix}/master-data/[controller]")]
public sealed class WarehousesController(IWarehouseService service) : ConsoleApiController
{
    /// <summary>
    /// 创建仓库
    /// </summary>
    /// <param name="input">创建参数</param>
    /// <returns>新记录主键</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<IdDto>> CreateAsync([FromBody] WarehouseCreationDto input)
        => CreatedResult(await service.CreateAsync(input));

    /// <summary>
    /// 更新仓库
    /// </summary>
    /// <param name="id">主键</param>
    /// <param name="input">更新参数</param>
    /// <returns>操作结果</returns>
    [HttpPut("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> UpdateAsync([FromRoute] long id, [FromBody] WarehouseUpdationDto input)
        => Result(await service.UpdateAsync(id, input));

    /// <summary>
    /// 删除仓库
    /// </summary>
    /// <param name="ids">主键列表</param>
    /// <returns>操作结果</returns>
    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> DeleteAsync([FromBody] long[] ids)
        => Result(await service.DeleteAsync(ids));

    /// <summary>
    /// 按主键获取仓库
    /// </summary>
    /// <param name="id">主键</param>
    /// <returns>仓库详情</returns>
    [HttpGet("{id:long}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WarehouseDto>> GetAsync([FromRoute] long id)
    {
        var dto = await service.GetAsync(id);
        return dto is null ? NotFound() : dto;
    }

    /// <summary>
    /// 分页查询仓库
    /// </summary>
    /// <param name="input">分页与关键字</param>
    /// <returns>分页结果</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<PageModelDto<WarehouseDto>>> GetPagedAsync([FromQuery] SearchPagedDto input)
        => await service.GetPagedAsync(input);
}
