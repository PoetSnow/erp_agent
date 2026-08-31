using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NXAI.Brain.Application.Contracts;
using NXAI.Brain.Application.Services;

namespace NXAI.AI.Brain.Controllers;

/// <summary>
/// AI 大脑 Config Store 接收 API（平台/租户推送；Integration 不访问本 API）。
/// </summary>
[ApiController]
[Route("api/ai/config")]
public sealed class BrainConfigController(
    RegulationSnapshotReceiveService regulationReceiveService,
    DeviceRegistryReceiveService deviceRegistryReceiveService,
    LlmProfileReceiveService llmProfileReceiveService,
    RegulationSnapshotResolver snapshotResolver) : ControllerBase
{
    /// <summary>
    /// 接收调理方案快照（幂等：snapshotId + version）。
    /// </summary>
    [HttpPut("regulation-snapshots")]
    [ProducesResponseType(typeof(ConfigReceiveResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ConfigReceiveResponseDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> PutRegulationSnapshotAsync(
        [FromBody] RegulationSnapshotPayloadDto payload,
        CancellationToken cancellationToken)
    {
        var (response, status) = await regulationReceiveService.ReceiveAsync(
            payload,
            ResolveSourceHost(),
            cancellationToken);
        return StatusCode(status, response);
    }

    /// <summary>
    /// 注册/更新设备上下文（deviceId → tenant/customer）。
    /// </summary>
    [HttpPut("device-registry")]
    [ProducesResponseType(typeof(ConfigReceiveResponseDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> PutDeviceRegistryAsync(
        [FromBody] DeviceRegistryUpsertDto input,
        CancellationToken cancellationToken)
    {
        var (response, status) = await deviceRegistryReceiveService.UpsertAsync(
            input,
            ResolveSourceHost(),
            cancellationToken);
        return StatusCode(status, response);
    }

    /// <summary>
    /// 接收 LLM 模型目录（Console 保存后同步；幂等按 code）。
    /// </summary>
    [HttpPut("llm-profiles")]
    [ProducesResponseType(typeof(ConfigReceiveResponseDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> PutLlmProfileAsync(
        [FromBody] LlmProfileUpsertDto input,
        CancellationToken cancellationToken)
    {
        var (response, status) = await llmProfileReceiveService.UpsertAsync(
            input,
            ResolveSourceHost(),
            cancellationToken);
        return StatusCode(status, response);
    }

    /// <summary>
    /// 按 deviceId 解析当前生效调理快照（供推理链路调试；LLM 后续接入）。
    /// </summary>
    [HttpGet("regulation-snapshots/resolve")]
    [ProducesResponseType(typeof(RegulationResolveResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RegulationResolveResponseDto>> ResolveRegulationSnapshotAsync(
        [FromQuery] long deviceId,
        CancellationToken cancellationToken)
    {
        if (deviceId <= 0)
        {
            return BadRequest(new { message = "deviceId 无效" });
        }

        var result = await snapshotResolver.ResolveByDeviceIdAsync(deviceId, cancellationToken);
        if (result is null)
        {
            return NotFound(new { message = "未找到设备注册信息" });
        }

        return Ok(result);
    }

    private string ResolveSourceHost()
    {
        var host = HttpContext.Request.Headers["X-Forwarded-Host"].FirstOrDefault();
        if (!string.IsNullOrWhiteSpace(host))
        {
            return host;
        }

        return HttpContext.Request.Host.Value ?? string.Empty;
    }
}
