using Microsoft.AspNetCore.Http;
using NXAI.Shared.WebApi.Routing;

namespace NXAI.Customer.API.Controllers;

/// <summary>
/// 诊断匹配维度子项管理
/// </summary>
[Route($"{ApiSurfaces.ConsoleRoutePrefix}/customer/[controller]")]
public sealed class DiagnosisMatchDimensionItemsController(IDiagnosisMatchDimensionItemService service) : ConsoleApiController
{
    /// <summary>
    /// 创建诊断匹配维度子项
    /// </summary>
    /// <param name="input">创建参数</param>
    /// <returns>新记录主键</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<IdDto>> CreateAsync([FromBody] DiagnosisMatchDimensionItemCreationDto input)
        => CreatedResult(await service.CreateAsync(input));

    /// <summary>
    /// 更新诊断匹配维度子项
    /// </summary>
    /// <param name="id">主键</param>
    /// <param name="input">更新参数</param>
    /// <returns>操作结果</returns>
    [HttpPut("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> UpdateAsync([FromRoute] long id, [FromBody] DiagnosisMatchDimensionItemUpdationDto input)
        => Result(await service.UpdateAsync(id, input));

    /// <summary>
    /// 删除诊断匹配维度子项
    /// </summary>
    /// <param name="ids">主键列表</param>
    /// <returns>操作结果</returns>
    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> DeleteAsync([FromBody] long[] ids)
        => Result(await service.DeleteAsync(ids));

    /// <summary>
    /// 按主键获取诊断匹配维度子项
    /// </summary>
    /// <param name="id">主键</param>
    /// <returns>诊断匹配维度子项详情</returns>
    [HttpGet("{id:long}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DiagnosisMatchDimensionItemDto>> GetAsync([FromRoute] long id)
    {
        var dto = await service.GetAsync(id);
        return dto is null ? NotFound() : dto;
    }

    /// <summary>
    /// 分页查询诊断匹配维度子项
    /// </summary>
    /// <param name="input">分页与关键字</param>
    /// <returns>分页结果</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<PageModelDto<DiagnosisMatchDimensionItemDto>>> GetPagedAsync([FromQuery] DiagnosisMatchDimensionItemSearchDto input)
        => await service.GetPagedAsync(input);
}
