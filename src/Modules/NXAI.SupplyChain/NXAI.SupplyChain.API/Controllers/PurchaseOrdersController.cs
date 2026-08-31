using Microsoft.AspNetCore.Http;
using NXAI.Shared.WebApi.Routing;
using NXAI.SupplyChain.Application.Contracts.Dtos.PurchaseOrder;
using NXAI.SupplyChain.Application.Contracts.Interfaces;

namespace NXAI.SupplyChain.API.Controllers;

/// <summary>
/// 采购订单管理
/// </summary>
[Route($"{ApiSurfaces.ConsoleRoutePrefix}/supply-chain/[controller]")]
public sealed class PurchaseOrdersController(IPurchaseOrderService service) : ConsoleApiController
{
    /// <summary>
    /// 分页查询采购订单
    /// </summary>
    /// <param name="input">分页、关键字、状态、供应商等筛选条件</param>
    /// <returns>采购订单分页结果</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<PageModelDto<PurchaseOrderDto>>> GetPagedAsync([FromQuery] PurchaseOrderSearchDto input)
        => await service.GetPagedAsync(input);

    /// <summary>
    /// 按主键获取采购订单详情（含明细行）
    /// </summary>
    /// <param name="id">采购订单主键</param>
    /// <returns>采购订单详情</returns>
    [HttpGet("{id:long}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PurchaseOrderDto>> GetAsync([FromRoute] long id)
    {
        var dto = await service.GetAsync(id);
        return dto is null ? NotFound() : dto;
    }

    /// <summary>
    /// 创建采购订单（含明细，可混合物料/产品行）
    /// </summary>
    /// <param name="input">创建参数（含幂等键与明细）</param>
    /// <returns>新采购订单主键</returns>
    [HttpPost]
    [ProducesResponseType(typeof(IdDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IdDto>> CreateAsync([FromBody] PurchaseOrderCreationDto input)
        => CreatedResult(await service.CreateAsync(input));

    /// <summary>
    /// 创建物料采购订单
    /// </summary>
    /// <param name="input">物料采购创建参数</param>
    /// <returns>新采购订单主键</returns>
    [HttpPost("materials")]
    [ProducesResponseType(typeof(IdDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IdDto>> CreateMaterialPurchaseAsync([FromBody] MaterialPurchaseOrderCreationDto input)
        => CreatedResult(await service.CreateMaterialPurchaseAsync(input));

    /// <summary>
    /// 创建成品采购订单
    /// </summary>
    /// <param name="input">成品采购创建参数</param>
    /// <returns>新采购订单主键</returns>
    [HttpPost("products")]
    [ProducesResponseType(typeof(IdDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IdDto>> CreateProductPurchaseAsync([FromBody] ProductPurchaseOrderCreationDto input)
        => CreatedResult(await service.CreateProductPurchaseAsync(input));

    /// <summary>
    /// 向采购订单追加明细（仅草稿状态）
    /// </summary>
    /// <param name="id">采购订单主键</param>
    /// <param name="input">明细行参数</param>
    /// <returns>新明细行主键</returns>
    [HttpPost("{id:long}/lines")]
    [ProducesResponseType(typeof(IdDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IdDto>> AddLineAsync([FromRoute] long id, [FromBody] PurchaseOrderLineCreationDto input)
        => CreatedResult(await service.AddLineAsync(id, input));

    /// <summary>
    /// 删除采购订单明细（仅草稿状态，且未收货）
    /// </summary>
    /// <param name="id">采购订单主键</param>
    /// <param name="lineId">明细行主键</param>
    /// <returns>操作结果</returns>
    [HttpDelete("{id:long}/lines/{lineId:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> RemoveLineAsync([FromRoute] long id, [FromRoute] long lineId)
        => Result(await service.RemoveLineAsync(id, lineId));

    /// <summary>
    /// 确认采购订单（草稿 → 已确认，确认后不可再改明细）
    /// </summary>
    /// <param name="id">采购订单主键</param>
    /// <returns>操作结果</returns>
    [HttpPost("{id:long}/confirm")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> ConfirmAsync([FromRoute] long id)
        => Result(await service.ConfirmAsync(id));

    /// <summary>
    /// 作废采购订单（草稿，或已确认且尚未收货）
    /// </summary>
    /// <param name="id">采购订单主键</param>
    /// <returns>操作结果</returns>
    [HttpPost("{id:long}/cancel")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> CancelAsync([FromRoute] long id)
        => Result(await service.CancelAsync(id));

    /// <summary>
    /// 按物料或产品比对各供应商历史采购价（半成品/成品/物料均可用）
    /// </summary>
    /// <param name="input">materialId 与 productId 二选一</param>
    [HttpGet("price-compare")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PurchasePriceCompareResultDto>> ComparePricesAsync(
        [FromQuery] PurchasePriceCompareQueryDto input)
    {
        if (input is null || (!input.MaterialId.HasValue && !input.ProductId.HasValue))
        {
            return BadRequest(new { message = "materialId 与 productId 须提供其一" });
        }

        return await service.ComparePricesAsync(input);
    }
}
