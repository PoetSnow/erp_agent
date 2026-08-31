using Microsoft.AspNetCore.Http;
using NXAI.Shared.WebApi.Routing;

namespace NXAI.Customer.API.Controllers;

/// <summary>
/// 医疗字典管理
/// </summary>
[Route($"{ApiSurfaces.ConsoleRoutePrefix}/customer/[controller]")]
public sealed class MedicalDictsController(IMedicalDictService service) : ConsoleApiController
{
    /// <summary>
    /// 创建医疗字典
    /// </summary>
    /// <param name="input">创建参数</param>
    /// <returns>新记录主键</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<IdDto>> CreateAsync([FromBody] MedicalDictCreationDto input)
        => CreatedResult(await service.CreateAsync(input));

    /// <summary>
    /// 更新医疗字典
    /// </summary>
    /// <param name="id">主键</param>
    /// <param name="input">更新参数</param>
    /// <returns>操作结果</returns>
    [HttpPut("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> UpdateAsync([FromRoute] long id, [FromBody] MedicalDictUpdationDto input)
        => Result(await service.UpdateAsync(id, input));

    /// <summary>
    /// 删除医疗字典
    /// </summary>
    /// <param name="ids">主键列表</param>
    /// <returns>操作结果</returns>
    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> DeleteAsync([FromBody] long[] ids)
        => Result(await service.DeleteAsync(ids));

    /// <summary>
    /// 按主键获取医疗字典
    /// </summary>
    /// <param name="id">主键</param>
    /// <returns>医疗字典详情</returns>
    [HttpGet("{id:long}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MedicalDictDto>> GetAsync([FromRoute] long id)
    {
        var dto = await service.GetAsync(id);
        return dto is null ? NotFound() : dto;
    }

    /// <summary>
    /// 分页查询医疗字典
    /// </summary>
    /// <param name="input">分页与关键字</param>
    /// <returns>分页结果</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<PageModelDto<MedicalDictDto>>> GetPagedAsync([FromQuery] MedicalDictSearchDto input)
        => await service.GetPagedAsync(input);
}
