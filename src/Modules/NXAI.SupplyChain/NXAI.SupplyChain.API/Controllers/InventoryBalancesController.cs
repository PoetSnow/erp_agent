using Microsoft.AspNetCore.Http;
using NXAI.Shared.WebApi.Routing;
using NXAI.SupplyChain.Application.Contracts.Dtos.Inventory;
using NXAI.SupplyChain.Application.Contracts.Interfaces;

namespace NXAI.SupplyChain.API.Controllers;

/// <summary>
/// 数量库存账查询
/// </summary>
[Route($"{ApiSurfaces.ConsoleRoutePrefix}/supply-chain/[controller]")]
public sealed class InventoryBalancesController(IInventoryQueryService service) : ConsoleApiController
{
    /// <summary>
    /// 分页查询库存账
    /// </summary>
    /// <param name="input">分页、仓库、物料/产品筛选条件</param>
    /// <returns>库存账分页结果</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<PageModelDto<InventoryBalanceDto>>> GetPagedAsync([FromQuery] InventoryBalanceSearchDto input)
        => await service.GetBalancePagedAsync(input);
}
