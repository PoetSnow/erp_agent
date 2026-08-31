using Microsoft.AspNetCore.Http;
using NXAI.Shared.WebApi.Routing;

namespace NXAI.MasterData.API.Controllers;

/// <summary>
/// 供应商管理
/// </summary>
[Route($"{ApiSurfaces.ConsoleRoutePrefix}/master-data/[controller]")]
public sealed class SuppliersController(ISupplierService service) : ConsoleApiController
{
    /// <summary>
    /// 创建供应商
    /// </summary>
    /// <param name="input">创建参数</param>
    /// <returns>新记录主键</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<IdDto>> CreateAsync([FromBody] SupplierCreationDto input)
        => CreatedResult(await service.CreateAsync(input));

    /// <summary>
    /// 更新供应商
    /// </summary>
    /// <param name="id">主键</param>
    /// <param name="input">更新参数</param>
    /// <returns>操作结果</returns>
    [HttpPut("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> UpdateAsync([FromRoute] long id, [FromBody] SupplierUpdationDto input)
        => Result(await service.UpdateAsync(id, input));

    /// <summary>
    /// 删除供应商
    /// </summary>
    /// <param name="ids">主键列表</param>
    /// <returns>操作结果</returns>
    [HttpDelete("{ids}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> DeleteAsync([FromRoute] string ids)
    {
        var idArr = ids.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(long.Parse).ToArray();
        return Result(await service.DeleteAsync(idArr));
    }

    /// <summary>
    /// 按主键获取供应商
    /// </summary>
    /// <param name="id">主键</param>
    /// <returns>供应商详情</returns>
    [HttpGet("{id:long}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SupplierDto>> GetAsync([FromRoute] long id)
    {
        var dto = await service.GetAsync(id);
        return dto is null ? NotFound() : dto;
    }

    /// <summary>
    /// 分页查询供应商
    /// </summary>
    /// <param name="input">分页与关键字</param>
    /// <returns>分页结果</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<PageModelDto<SupplierDto>>> GetPagedAsync([FromQuery] SearchPagedDto input)
        => await service.GetPagedAsync(input);
}
