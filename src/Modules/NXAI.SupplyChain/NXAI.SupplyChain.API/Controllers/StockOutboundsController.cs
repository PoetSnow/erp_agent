using Microsoft.AspNetCore.Http;
using NXAI.Shared.WebApi.Routing;
using NXAI.SupplyChain.Application.Contracts.Dtos.StockOutbound;
using NXAI.SupplyChain.Application.Contracts.Interfaces;

namespace NXAI.SupplyChain.API.Controllers;

/// <summary>
/// 出库单管理（销售出库等）
/// </summary>
[Route($"{ApiSurfaces.ConsoleRoutePrefix}/supply-chain/[controller]")]
public sealed class StockOutboundsController(IStockOutboundService service) : ConsoleApiController
{
    /// <summary>
    /// 分页查询出库单
    /// </summary>
    /// <param name="input">分页、状态、销售订单等筛选条件</param>
    /// <returns>出库单分页结果</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<PageModelDto<StockOutboundDto>>> GetPagedAsync([FromQuery] StockOutboundSearchDto input)
        => await service.GetPagedAsync(input);

    [HttpGet("fulfillment/{salesOrderId:long}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StockOutboundFulfillmentDto>> GetFulfillmentAsync([FromRoute] long salesOrderId)
    {
        var dto = await service.GetFulfillmentAsync(salesOrderId);
        return dto is null ? NotFound() : dto;
    }

    /// <summary>
    /// 按主键获取出库单详情（含明细行）
    /// </summary>
    /// <param name="id">出库单主键</param>
    /// <returns>出库单详情</returns>
    [HttpGet("{id:long}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StockOutboundDto>> GetAsync([FromRoute] long id)
    {
        var dto = await service.GetAsync(id);
        return dto is null ? NotFound() : dto;
    }

    /// <summary>
    /// 创建销售出库单（草稿，关联已确认销售订单）
    /// </summary>
    /// <param name="input">销售出库创建参数</param>
    /// <returns>新出库单主键</returns>
    [HttpPost("sales")]
    [ProducesResponseType(typeof(IdDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<IdDto>> CreateSalesOutboundAsync([FromBody] SalesOutboundCreationDto input)
        => CreatedResult(await service.CreateSalesOutboundAsync(input));

    /// <summary>
    /// 出库单过账（扣减库存、更新销售发货数量）
    /// </summary>
    /// <param name="id">出库单主键</param>
    /// <returns>操作结果</returns>
    [HttpPost("{id:long}/post")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> PostAsync([FromRoute] long id)
        => Result(await service.PostAsync(id));

    /// <summary>
    /// 作废出库单（仅草稿/未过账状态）
    /// </summary>
    /// <param name="id">出库单主键</param>
    /// <returns>操作结果</returns>
    [HttpPost("{id:long}/void")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> VoidAsync([FromRoute] long id)
        => Result(await service.VoidAsync(id));
}
