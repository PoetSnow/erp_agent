using Microsoft.AspNetCore.Http;
using NXAI.Shared.WebApi.Routing;

namespace NXAI.Manufacturing.API.Controllers;

/// <summary>
/// 生产工单：下达、领料（成品入库见 ProductUnits）
/// </summary>
[Route($"{ApiSurfaces.ConsoleRoutePrefix}/manufacturing/[controller]")]
public sealed class WorkOrdersController(IWorkOrderService service) : ConsoleApiController
{
    /// <summary>
    /// 分页查询生产工单
    /// </summary>
    /// <param name="input">分页与关键字</param>
    /// <returns>工单分页结果</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<PageModelDto<WorkOrderDto>>> GetPagedAsync([FromQuery] SearchPagedDto input)
        => await service.GetPagedAsync(input);

    /// <summary>
    /// 分页查询领料单（兼容旧路径，推荐使用 WorkOrderIssuesController）
    /// </summary>
    [HttpGet("issues")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<PageModelDto<WorkOrderIssueDto>>> GetIssuesPagedAsync([FromQuery] WorkOrderIssueSearchDto input)
        => await service.GetIssuesPagedAsync(input);

    /// <summary>
    /// 按主键获取领料单详情（兼容旧路径，推荐使用 WorkOrderIssuesController）
    /// </summary>
    [HttpGet("issues/{issueId:long}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WorkOrderIssueDto>> GetIssueAsync([FromRoute] long issueId)
    {
        var dto = await service.GetIssueAsync(issueId);
        return dto is null ? NotFound() : dto;
    }

    /// <summary>
    /// 按主键获取历史完工入库单详情（legacy 只读；成品入库请使用 ProductUnits 批量入库）
    /// </summary>
    /// <param name="receiptId">完工入库单主键</param>
    /// <returns>完工入库单详情</returns>
    [HttpGet("receipts/{receiptId:long}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WorkOrderReceiptDto>> GetReceiptAsync([FromRoute] long receiptId)
    {
        var dto = await service.GetReceiptAsync(receiptId);
        return dto is null ? NotFound() : dto;
    }

    /// <summary>
    /// 按主键获取生产工单详情
    /// </summary>
    /// <param name="id">工单主键</param>
    /// <returns>工单详情</returns>
    [HttpGet("{id:long}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WorkOrderDto>> GetAsync([FromRoute] long id)
    {
        var dto = await service.GetAsync(id);
        return dto is null ? NotFound() : dto;
    }

    /// <summary>
    /// 创建生产工单
    /// </summary>
    /// <param name="input">创建参数</param>
    /// <returns>新工单主键</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<IdDto>> CreateAsync([FromBody] WorkOrderCreationDto input)
        => CreatedResult(await service.CreateAsync(input));

    /// <summary>
    /// 更新生产工单
    /// </summary>
    /// <param name="id">工单主键</param>
    /// <param name="input">更新参数</param>
    /// <returns>操作结果</returns>
    [HttpPut("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> UpdateAsync([FromRoute] long id, [FromBody] WorkOrderUpdationDto input)
        => Result(await service.UpdateAsync(id, input));

    /// <summary>
    /// 批量删除生产工单
    /// </summary>
    /// <param name="ids">工单主键列表</param>
    /// <returns>操作结果</returns>
    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> DeleteAsync([FromBody] long[] ids)
        => Result(await service.DeleteAsync(ids));

    /// <summary>
    /// 下达生产工单（草稿 → 已下达）
    /// </summary>
    /// <param name="id">工单主键</param>
    /// <returns>操作结果</returns>
    [HttpPost("{id:long}/release")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> ReleaseAsync([FromRoute] long id)
        => Result(await service.ReleaseAsync(id));

    /// <summary>
    /// 作废生产工单（草稿，或已下达且未领料/未完工/无 Unit）
    /// </summary>
    /// <param name="id">工单主键</param>
    /// <returns>操作结果</returns>
    [HttpPost("{id:long}/cancel")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> CancelAsync([FromRoute] long id)
        => Result(await service.CancelAsync(id));

    /// <summary>
    /// 创建领料单（兼容旧路径，推荐使用 WorkOrderIssuesController）
    /// </summary>
    [HttpPost("issues")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<IdDto>> CreateIssueAsync([FromBody] WorkOrderIssueCreationDto input)
        => CreatedResult(await service.CreateIssueAsync(input));

    /// <summary>
    /// 更新草稿领料单（兼容旧路径）
    /// </summary>
    [HttpPut("issues/{issueId:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> UpdateIssueAsync([FromRoute] long issueId, [FromBody] WorkOrderIssueUpdationDto input)
        => Result(await service.UpdateIssueAsync(issueId, input));

    /// <summary>
    /// 作废草稿领料单（兼容旧路径）
    /// </summary>
    [HttpPost("issues/{issueId:long}/cancel")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> CancelIssueAsync([FromRoute] long issueId)
        => Result(await service.CancelIssueAsync(issueId));

    /// <summary>
    /// 领料单过账（兼容旧路径）
    /// </summary>
    [HttpPost("issues/{issueId:long}/post")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> PostIssueAsync([FromRoute] long issueId, [FromBody] WorkOrderIssuePostDto? input = null)
        => Result(await service.PostIssueAsync(issueId, input));
}
