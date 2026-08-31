using Microsoft.AspNetCore.Http;
using NXAI.Shared.WebApi.Routing;
using NXAI.SupplyChain.Application.Contracts.Dtos.StockInbound;
using NXAI.SupplyChain.Application.Contracts.Interfaces;

namespace NXAI.SupplyChain.API.Controllers;

/// <summary>
/// 入库单管理（采购入库 / 生产入库）
/// </summary>
[Route($"{ApiSurfaces.ConsoleRoutePrefix}/supply-chain/[controller]")]
public sealed class StockInboundsController(IStockInboundService service) : ConsoleApiController
{
    /// <summary>
    /// 分页查询入库单
    /// </summary>
    /// <param name="input">分页、关键字、状态、采购单、仓库等筛选条件</param>
    /// <returns>入库单分页结果</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<PageModelDto<StockInboundDto>>> GetPagedAsync([FromQuery] StockInboundSearchDto input)
        => await service.GetPagedAsync(input);

    /// <summary>
    /// 按主键获取入库单详情（含明细行）
    /// </summary>
    /// <param name="id">入库单主键</param>
    /// <returns>入库单详情</returns>
    [HttpGet("{id:long}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StockInboundDto>> GetAsync([FromRoute] long id)
    {
        var dto = await service.GetAsync(id);
        return dto is null ? NotFound() : dto;
    }

    /// <summary>
    /// 创建采购入库单（草稿，关联已确认采购单）
    /// </summary>
    /// <param name="input">采购入库创建参数（仓库、采购单、入库明细）</param>
    /// <returns>新入库单主键</returns>
    [HttpPost("purchase")]
    [ProducesResponseType(typeof(IdDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IdDto>> CreatePurchaseInboundAsync([FromBody] PurchaseInboundCreationDto input)
        => CreatedResult(await service.CreatePurchaseInboundAsync(input));

    /// <summary>
    /// 入库单过账（更新采购收货数量、库存余额与库存流水）
    /// </summary>
    /// <param name="id">入库单主键</param>
    /// <returns>操作结果</returns>
    [HttpPost("{id:long}/post")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> PostAsync([FromRoute] long id)
        => Result(await service.PostAsync(id));

    /// <summary>
    /// 生产入库过账（按产品 SN 列表）
    /// </summary>
    /// <param name="id">入库单主键</param>
    /// <param name="input">产品序列号列表</param>
    /// <returns>操作结果</returns>
    [HttpPost("{id:long}/post-production")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> PostProductionAsync([FromRoute] long id, [FromBody] ProductionInboundPostDto input)
        => Result(await service.PostProductionAsync(id, input));
}
