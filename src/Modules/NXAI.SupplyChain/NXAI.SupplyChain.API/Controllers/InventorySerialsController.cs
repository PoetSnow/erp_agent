using Microsoft.AspNetCore.Http;
using NXAI.Shared.WebApi.Routing;
using NXAI.SupplyChain.Application.Contracts.Dtos.Inventory;
using NXAI.SupplyChain.Application.Contracts.Interfaces;

namespace NXAI.SupplyChain.API.Controllers;

/// <summary>
/// 序列号库存档案查询
/// </summary>
[Route($"{ApiSurfaces.ConsoleRoutePrefix}/supply-chain/[controller]")]
public sealed class InventorySerialsController(IInventoryQueryService service) : ConsoleApiController
{
    /// <summary>
    /// 分页查询序列号档案（支持 SN 前缀关键字）
    /// </summary>
    /// <param name="input">分页、仓库、物料/产品、状态筛选条件</param>
    /// <returns>序列号档案分页结果</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<PageModelDto<InventorySerialDto>>> GetPagedAsync([FromQuery] InventorySerialSearchDto input)
        => await service.GetSerialPagedAsync(input);
}
