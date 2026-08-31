using Microsoft.AspNetCore.Http;
using NXAI.Manufacturing.Application.Contracts.Dtos;
using NXAI.Manufacturing.Application.Contracts.Interfaces;
using NXAI.Shared.WebApi.Routing;

namespace NXAI.Manufacturing.API.Controllers;

/// <summary>
/// 生产领料单（独立资源，支持分页追溯与部分领料）
/// </summary>
[Route($"{ApiSurfaces.ConsoleRoutePrefix}/manufacturing/[controller]")]
public sealed class WorkOrderIssuesController(IWorkOrderService service) : ConsoleApiController
{
    /// <summary>
    /// 分页查询领料单
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<PageModelDto<WorkOrderIssueDto>>> GetPagedAsync([FromQuery] WorkOrderIssueSearchDto input)
        => await service.GetIssuesPagedAsync(input);

    /// <summary>
    /// 按主键获取领料单详情（含明细行与序列号）
    /// </summary>
    [HttpGet("{id:long}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WorkOrderIssueDto>> GetAsync([FromRoute] long id)
    {
        var dto = await service.GetIssueAsync(id);
        return dto is null ? NotFound() : dto;
    }

    /// <summary>
    /// 创建领料单草稿
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<IdDto>> CreateAsync([FromBody] WorkOrderIssueCreationDto input)
        => CreatedResult(await service.CreateIssueAsync(input));

    /// <summary>
    /// 更新草稿领料单（调整本次领料数量；不校验仓库库存，过账时再校验）
    /// </summary>
    [HttpPut("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> UpdateAsync([FromRoute] long id, [FromBody] WorkOrderIssueUpdationDto input)
        => Result(await service.UpdateIssueAsync(id, input));

    /// <summary>
    /// 作废草稿领料单
    /// </summary>
    [HttpPost("{id:long}/cancel")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> CancelAsync([FromRoute] long id)
        => Result(await service.CancelIssueAsync(id));

    /// <summary>
    /// 领料单过账
    /// </summary>
    [HttpPost("{id:long}/post")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> PostAsync([FromRoute] long id, [FromBody] WorkOrderIssuePostDto? input = null)
        => Result(await service.PostIssueAsync(id, input));
}
