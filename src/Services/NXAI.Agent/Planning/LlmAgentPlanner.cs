using System.Text.Json;
using Microsoft.Extensions.Logging;
using NXAI.Agent.Application.Llm;
using NXAI.Agent.Application.Models;
using NXAI.Agent.Application.Options;

namespace NXAI.Agent.Application.Planning;

/// <summary>
/// 根据「接口文档」（Capability 目录）+ 历史观察结果，由 LLM 决定下一步：调哪个 API / 追问 / 确认 / 结束。
/// </summary>
public sealed class LlmAgentPlanner(
    IChatCompletionClient llm,
    IAgentLlmRuntime llmRuntime,
    IPromptCatalog prompts,
    ILogger<LlmAgentPlanner> logger) : IAgentPlanner
{
    /// <inheritdoc />
    public async Task<AgentPlanDecision> NextAsync(
        AgentSession session,
        string userMessage,
        IReadOnlyList<AgentCapabilityDefinition> tools,
        IReadOnlyList<AgentPlanObservation> observations,
        string? knowledgeContext = null,
        CancellationToken ct = default)
    {
        // Action 车道不再注入知识片段（Knowledge 已由 Lane Router 分流）；保留参数兼容调用方
        _ = knowledgeContext;

        if (!llmRuntime.Enabled || !llmRuntime.GetActive().IsReady)
        {
            return new AgentPlanDecision
            {
                Action = "clarify",
                Question = "当前 LLM 未就绪，无法自动编排。请稍后再试，或联系管理员检查 Agent:Llm 配置。",
                Reason = "llm_unavailable"
            };
        }

        try
        {
            var catalog = tools.Select(t => new
            {
                code = t.Code,
                name = t.Name,
                when_to_use = Truncate(t.WhenToUse, 80),
                domain = t.Domain,
                confirm_required = t.ConfirmRequired,
                parameters = t.Parameters.Select(p => new
                {
                    name = p.Name,
                    required = p.Required,
                    type = p.Type
                })
            });

            var obsText = observations.Count == 0
                ? "(尚无调用结果)"
                : string.Join("\n---\n", observations.Select((o, i) =>
                {
                    var args = o.Arguments is { Count: > 0 }
                        ? string.Join(", ", o.Arguments.Select(kv => $"{kv.Key}={kv.Value}"))
                        : "-";
                    var http = o.HttpStatusCode?.ToString() ?? "-";
                    var kind = o.ErrorKind ?? "-";
                    return
                        $"#{i + 1} tool={o.Tool} success={o.Success} http_status={http} error_kind={kind}\n" +
                        $"arguments={args}\nsummary={Truncate(o.Summary, 400)}\nerror={o.Error ?? "-"}";
                }));

            var history = string.Join("\n", session.Messages.TakeLast(4).Select(m => $"{m.Role}: {Truncate(m.Content, 200)}"));

            // Action 车道：不传知识片段（Knowledge 问答已由 Lane Router 分流）
            var system = prompts.RenderPlannerSystem();
            var user = prompts.RenderPlannerUser(new Dictionary<string, string>
            {
                // 本地小模型常仅 2048 context：压缩 tools/历史
                ["tools_json"] = Truncate(JsonSerializer.Serialize(catalog), 1800),
                ["observations"] = Truncate(obsText, 900),
                ["history"] = string.IsNullOrWhiteSpace(history) ? "(空)" : history,
                ["message"] = Truncate(userMessage, 400),
                ["confirmed"] = (session.Slots.GetValueOrDefault("_confirmed") ?? "false")
            });

            var raw = await llm.CompleteJsonAsync(system, user, ct);
            var decision = Parse(raw, tools);
            logger.LogInformation(
                "Planner action={Action} tool={Tool} reason={Reason}",
                decision.Action, decision.Tool ?? "-", decision.Reason ?? "-");
            return decision;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Planner failed");
            return new AgentPlanDecision
            {
                Action = "clarify",
                Question = "编排规划暂时失败，请稍后再试或换一种说法说明你的需求。",
                Reason = "planner_error"
            };
        }
    }

    private static AgentPlanDecision Parse(string raw, IReadOnlyList<AgentCapabilityDefinition> tools)
    {
        using var doc = JsonDocument.Parse(ExtractJsonObject(raw));
        var root = doc.RootElement;
        var action = root.TryGetProperty("action", out var a)
            ? a.GetString()?.Trim().ToLowerInvariant() ?? "clarify"
            : "clarify";

        var tool = root.TryGetProperty("tool", out var t) ? t.GetString()?.Trim() : null;
        var question = root.TryGetProperty("question", out var q) ? q.GetString() : null;
        var reason = root.TryGetProperty("reason", out var r) ? r.GetString() : null;

        var args = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (root.TryGetProperty("arguments", out var argsEl) && argsEl.ValueKind == JsonValueKind.Object)
        {
            foreach (var p in argsEl.EnumerateObject())
            {
                if (p.Value.ValueKind == JsonValueKind.Null)
                {
                    continue;
                }

                var v = p.Value.ValueKind == JsonValueKind.String
                    ? p.Value.GetString()
                    : p.Value.ToString();
                if (!string.IsNullOrWhiteSpace(v))
                {
                    args[p.Name] = v!;
                }
            }
        }

        if (action is "call_tool" or "call" or "tool")
        {
            action = "call_tool";
            if (string.IsNullOrWhiteSpace(tool)
                || tools.All(x => !string.Equals(x.Code, tool, StringComparison.OrdinalIgnoreCase)))
            {
                return new AgentPlanDecision
                {
                    Action = "clarify",
                    Question = "我需要调用的接口不在可用目录中。请换一种业务描述，或联系管理员补充 Capability。",
                    Reason = "unknown_tool"
                };
            }
        }
        else if (action is "ask" or "clarify" or "clarification")
        {
            action = "clarify";
            if (string.IsNullOrWhiteSpace(question))
            {
                question = "请再补充一点信息，例如商品 SKU、品名或订单号。";
            }
        }
        else if (action is "confirm" or "approval")
        {
            action = "confirm";
            if (string.IsNullOrWhiteSpace(question))
            {
                question = "该操作需要你确认后才能继续，是否继续？";
            }
        }
        else
        {
            action = "finish";
        }

        return new AgentPlanDecision
        {
            Action = action,
            Tool = tool,
            Arguments = args,
            Question = question,
            Reason = reason
        };
    }

    private static string ExtractJsonObject(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            return """{"action":"clarify","question":"请再说一次你的需求。"}""";
        }

        var s = raw.Trim();
        if (s.StartsWith("```", StringComparison.Ordinal))
        {
            var start = s.IndexOf('{');
            var end = s.LastIndexOf('}');
            if (start >= 0 && end > start)
            {
                return s[start..(end + 1)];
            }
        }

        var i = s.IndexOf('{');
        var j = s.LastIndexOf('}');
        if (i >= 0 && j > i)
        {
            return s[i..(j + 1)];
        }

        return s;
    }

    private static string Truncate(string? s, int max) =>
        string.IsNullOrEmpty(s) ? string.Empty : s.Length <= max ? s : s[..max] + "...";
}
