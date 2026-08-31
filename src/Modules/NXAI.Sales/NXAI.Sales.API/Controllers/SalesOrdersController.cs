using Microsoft.AspNetCore.Http;
using NXAI.Shared.WebApi.Routing;

namespace NXAI.Sales.API.Controllers;

/// <summary>
/// 销售订单管理
/// </summary>
[Route($"{ApiSurfaces.ConsoleRoutePrefix}/sales/[controller]")]
public sealed class SalesOrdersController(ISalesOrderService service) : ConsoleApiController
{
    /// <summary>
    /// 分页查询销售订单
    /// </summary>
    /// <param name="input">分页、状态、客户等筛选条件</param>
    /// <returns>销售订单分页结果</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<PageModelDto<SalesOrderDto>>> GetPagedAsync([FromQuery] SalesOrderSearchDto input)
        => await service.GetPagedAsync(input);

    /// <summary>
    /// 按主键获取销售订单详情（含明细行）
    /// </summary>
    /// <param name="id">销售订单主键</param>
    /// <returns>销售订单详情</returns>
    [HttpGet("{id:long}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SalesOrderDto>> GetAsync([FromRoute] long id)
    {
        var dto = await service.GetAsync(id);
        return dto is null ? NotFound() : dto;
    }

    /// <summary>
    /// 创建销售订单（含明细，支持幂等键）
    /// </summary>
    /// <param name="input">创建参数</param>
    /// <returns>新销售订单主键</returns>
    [HttpPost]
    [ProducesResponseType(typeof(IdDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<IdDto>> CreateAsync([FromBody] SalesOrderCreationDto input)
        => CreatedResult(await service.CreateAsync(input));

    /// <summary>
    /// 确认销售订单（草稿 → 已确认）
    /// </summary>
    /// <param name="id">销售订单主键</param>
    /// <returns>操作结果</returns>
    [HttpPost("{id:long}/confirm")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> ConfirmAsync([FromRoute] long id)
        => Result(await service.ConfirmAsync(id));

    /// <summary>
    /// 更新销售订单（仅草稿状态）
    /// </summary>
    /// <param name="id">销售订单主键</param>
    /// <param name="input">更新参数</param>
    /// <returns>操作结果</returns>
    [HttpPut("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> UpdateAsync([FromRoute] long id, [FromBody] SalesOrderUpdationDto input)
        => Result(await service.UpdateAsync(id, input));
}
