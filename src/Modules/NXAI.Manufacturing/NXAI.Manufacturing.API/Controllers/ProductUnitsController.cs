using Microsoft.AspNetCore.Http;
using NXAI.Manufacturing.Application.Contracts.Dtos;
using NXAI.Manufacturing.Application.Contracts.Interfaces;
using NXAI.Shared.WebApi.Routing;

namespace NXAI.Manufacturing.API.Controllers;

/// <summary>
/// 产品单元（单台设备）：测试 → 绑定 SN → 封盖 → 生产入库
/// </summary>
[Route($"{ApiSurfaces.ConsoleRoutePrefix}/product-units")]
public sealed class ProductUnitsController(IProductUnitService service) : ConsoleApiController
{
    /// <summary>
    /// 分页查询产品单元
    /// </summary>
    /// <param name="input">分页与关键字</param>
    /// <returns>产品单元分页结果</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<PageModelDto<ProductUnitDto>>> GetPagedAsync([FromQuery] SearchPagedDto input)
        => await service.GetPagedAsync(input);

    /// <summary>
    /// 按主键获取产品单元详情
    /// </summary>
    /// <param name="id">产品单元主键</param>
    /// <returns>产品单元详情</returns>
    [HttpGet("{id:long}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductUnitDto>> GetAsync([FromRoute] long id)
    {
        var dto = await service.GetAsync(id);
        return dto is null ? NotFound() : dto;
    }

    /// <summary>
    /// 创建产品单元（关联生产工单）
    /// </summary>
    /// <param name="input">创建参数</param>
    /// <returns>新产品单元主键</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<IdDto>> CreateAsync([FromBody] ProductUnitCreationDto input)
        => CreatedResult(await service.CreateAsync(input));

    /// <summary>
    /// 绑定组件（须测试通过后绑定主板/传感器 SN，避免测试失败需解绑）
    /// </summary>
    /// <param name="id">产品单元主键</param>
    /// <param name="input">组件绑定参数</param>
    /// <returns>操作结果</returns>
    [HttpPost("{id:long}/bind-component")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> BindComponentAsync([FromRoute] long id, [FromBody] ProductUnitBindComponentDto input)
        => Result(await service.BindComponentAsync(id, input));

    /// <summary>
    /// 批量绑定组件（一次提交绑定主板、传感器等多个关键件）
    /// </summary>
    /// <param name="id">产品单元主键</param>
    /// <param name="input">批量绑定参数</param>
    /// <returns>操作结果</returns>
    [HttpPost("{id:long}/bind-components")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> BindComponentsAsync([FromRoute] long id, [FromBody] ProductUnitBindComponentsDto input)
        => Result(await service.BindComponentsAsync(id, input));

    /// <summary>
    /// 记录测试结果（组装中/测试中/测试失败可提交；通过后才可绑定 SN）
    /// </summary>
    /// <param name="id">产品单元主键</param>
    /// <param name="input">测试结果</param>
    /// <returns>操作结果</returns>
    [HttpPost("{id:long}/test")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> RecordTestAsync([FromRoute] long id, [FromBody] ProductUnitTestDto input)
        => Result(await service.RecordTestAsync(id, input));

    /// <summary>
    /// 封盖（须已绑定主板与传感器 SN，系统生成产品 SN）
    /// </summary>
    /// <param name="id">产品单元主键</param>
    /// <returns>封盖后的产品单元详情</returns>
    [HttpPost("{id:long}/seal")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<ProductUnitDto>> SealAsync([FromRoute] long id)
    {
        var result = await service.SealAsync(id);
        return result.IsSuccess ? Ok(result.Content) : Result(result);
    }

    /// <summary>
    /// 批量创建生产入库（已封盖产品单元）
    /// </summary>
    /// <param name="input">待入库的产品单元 Id 列表</param>
    /// <returns>入库单主键</returns>
    [HttpPost("production-inbound")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<IdDto>> CreateProductionInboundAsync([FromBody] ProductUnitInboundDto input)
        => CreatedResult(await service.CreateProductionInboundAsync(input));
}
