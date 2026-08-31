using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NXAI.Brain.Application.Contracts;
using NXAI.Brain.Application.Services;

namespace NXAI.AI.Brain.Controllers;

/// <summary>调理解析 API：按设备/客户激活快照匹配规则并返回推荐。</summary>
[ApiController]
[Route("api/ai/regulation")]
public sealed class RegulationEvaluateController(RegulationEvaluateService evaluateService) : ControllerBase
{
    /// <summary>执行调理解析（规则匹配；可选填充 LLM 结果字段）。</summary>
    [HttpPost("evaluate")]
    [ProducesResponseType(typeof(RegulationEvaluateResponseDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<RegulationEvaluateResponseDto>> EvaluateAsync(
        [FromBody] RegulationEvaluateRequestDto request,
        CancellationToken cancellationToken)
    {
        if (request.DeviceId <= 0)
        {
            return BadRequest(new { message = "deviceId 无效" });
        }

        return Ok(await evaluateService.EvaluateAsync(request, cancellationToken));
    }
}
