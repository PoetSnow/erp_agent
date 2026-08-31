using Microsoft.AspNetCore.Mvc;
using NXAI.Agent.Application.Abstractions;
using NXAI.Agent.Application.Context;
using NXAI.Agent.Application.Contracts;
using NXAI.Agent.Application.Identity;
using NXAI.Agent.Application.Options;
using Microsoft.Extensions.Options;

namespace NXAI.Agent.Application.Controllers;

/// <summary>对话与会话审计 HTTP API（Identity → Context → Orchestrator）。</summary>
[ApiController]
[Route("api/agent")]
public sealed class AgentChatController(
    IAgentOrchestrator orchestrator,
    IAgentAuditStore audit,
    IIdentityResolver identity,
    IUserContextAccessor userContext,
    IOptionsMonitor<AgentOptions> options) : ControllerBase
{
    /// <summary>多轮对话入口（Identity → Context → Runtime）。</summary>
    [HttpPost("chat")]
    public async Task<ActionResult<AgentChatResponse>> Chat([FromBody] AgentChatRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Message))
        {
            return BadRequest(new { message = "Message is required" });
        }

        var traceId = Guid.NewGuid().ToString("N");
        var ctx = identity.Resolve(
            HttpContext,
            request.UserId,
            request.TenantId,
            request.Roles,
            request.PermissionCodes,
            request.AccessToken,
            request.Confirmed,
            options.CurrentValue.Channel,
            traceId);

        userContext.Current = ctx;
        try
        {
            var result = await orchestrator.ChatAsync(request, ct);
            return Ok(result);
        }
        finally
        {
            userContext.Current = null;
        }
    }

    /// <summary>按会话查看审计。</summary>
    [HttpGet("sessions/{sessionId}/audit")]
    public async Task<IActionResult> Audit(string sessionId, CancellationToken ct)
    {
        var rows = await audit.ListBySessionAsync(sessionId, ct);
        return Ok(rows);
    }
}
