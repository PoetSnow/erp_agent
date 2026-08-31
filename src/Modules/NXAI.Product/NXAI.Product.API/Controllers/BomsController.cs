using Microsoft.AspNetCore.Http;
using NXAI.Shared.WebApi.Routing;

namespace NXAI.Product.API.Controllers;

/// <summary>
/// BOM 头
/// </summary>
[Route($"{ApiSurfaces.ConsoleRoutePrefix}/product/[controller]")]
public sealed class BomsController(IBomService service) : ConsoleApiController
{
    /// <summary>
    /// 分页查询生产 BOM
    /// </summary>
    /// <param name="input">分页与关键字</param>
    /// <returns>分页结果</returns>
    [HttpGet("manufacturing")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<PageModelDto<BomDto>>> GetManufacturingPagedAsync([FromQuery] SearchPagedDto input)
        => await service.GetManufacturingPagedAsync(input);

    /// <summary>
    /// 分页查询销售套装 BOM
    /// </summary>
    /// <param name="input">分页与关键字</param>
    /// <returns>分页结果</returns>
    [HttpGet("sales-kit")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<PageModelDto<BomDto>>> GetSalesKitPagedAsync([FromQuery] SearchPagedDto input)
        => await service.GetSalesKitPagedAsync(input);

    /// <summary>
    /// 创建生产 BOM（子件仅允许物料）
    /// </summary>
    /// <param name="input">创建参数</param>
    /// <returns>新记录主键</returns>
    [HttpPost("manufacturing")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<IdDto>> CreateManufacturingAsync([FromBody] BomCreationDto input)
        => CreatedResult(await service.CreateManufacturingAsync(input));

    /// <summary>
    /// 创建销售套装 BOM（子件仅允许成品）
    /// </summary>
    /// <param name="input">创建参数</param>
    /// <returns>新记录主键</returns>
    [HttpPost("sales-kit")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<IdDto>> CreateSalesKitAsync([FromBody] BomCreationDto input)
        => CreatedResult(await service.CreateSalesKitAsync(input));

    /// <summary>
    /// 创建 BOM
    /// </summary>
    /// <param name="input">创建参数</param>
    /// <returns>新记录主键</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<IdDto>> CreateAsync([FromBody] BomCreationDto input)
        => CreatedResult(await service.CreateAsync(input));

    /// <summary>
    /// 更新 BOM
    /// </summary>
    /// <param name="id">主键</param>
    /// <param name="input">更新参数</param>
    /// <returns>操作结果</returns>
    [HttpPut("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> UpdateAsync([FromRoute] long id, [FromBody] BomUpdationDto input)
        => Result(await service.UpdateAsync(id, input));

    /// <summary>
    /// 批量删除 BOM
    /// </summary>
    /// <param name="ids">主键列表</param>
    /// <returns>操作结果</returns>
    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> DeleteAsync([FromBody] long[] ids)
        => Result(await service.DeleteAsync(ids));

    /// <summary>
    /// 按主键获取 BOM
    /// </summary>
    /// <param name="id">主键</param>
    /// <returns>BOM 详情</returns>
    [HttpGet("{id:long}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BomDto>> GetAsync([FromRoute] long id)
    {
        var dto = await service.GetAsync(id);
        return dto is null ? NotFound() : dto;
    }

    /// <summary>
    /// 分页查询 BOM
    /// </summary>
    /// <param name="input">分页与关键字</param>
    /// <returns>分页结果</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<PageModelDto<BomDto>>> GetPagedAsync([FromQuery] SearchPagedDto input)
        => await service.GetPagedAsync(input);
}
