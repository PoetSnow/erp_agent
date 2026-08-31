using Microsoft.AspNetCore.Http;
using NXAI.Shared.WebApi.Routing;
using NXAI.SupplyChain.Application.Contracts.Dtos.PurchaseReturn;
using NXAI.SupplyChain.Application.Contracts.Interfaces;

namespace NXAI.SupplyChain.API.Controllers;

/// <summary>
/// 采购退货管理
/// </summary>
[Route($"{ApiSurfaces.ConsoleRoutePrefix}/supply-chain/[controller]")]
public sealed class PurchaseReturnsController(IPurchaseReturnService service) : ConsoleApiController
{
    /// <summary>
    /// 分页查询采购退货单
    /// </summary>
    /// <param name="input">分页、状态、采购单等筛选条件</param>
    /// <returns>采购退货单分页结果</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<PageModelDto<PurchaseReturnDto>>> GetPagedAsync([FromQuery] PurchaseReturnSearchDto input)
        => await service.GetPagedAsync(input);

    /// <summary>
    /// 按主键获取采购退货单详情（含明细行）
    /// </summary>
    /// <param name="id">采购退货单主键</param>
    /// <returns>采购退货单详情</returns>
    [HttpGet("{id:long}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PurchaseReturnDto>> GetAsync([FromRoute] long id)
    {
        var dto = await service.GetAsync(id);
        return dto is null ? NotFound() : dto;
    }

    /// <summary>
    /// 创建采购退货单
    /// </summary>
    /// <param name="input">创建参数（关联采购单与退货明细）</param>
    /// <returns>新采购退货单主键</returns>
    [HttpPost]
    [ProducesResponseType(typeof(IdDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<IdDto>> CreateAsync([FromBody] PurchaseReturnCreationDto input)
        => CreatedResult(await service.CreateAsync(input));

    /// <summary>
    /// 采购退货单过账（扣减库存、更新序列号状态）
    /// </summary>
    /// <param name="id">采购退货单主键</param>
    /// <returns>操作结果</returns>
    [HttpPost("{id:long}/post")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> PostAsync([FromRoute] long id)
        => Result(await service.PostAsync(id));
}
