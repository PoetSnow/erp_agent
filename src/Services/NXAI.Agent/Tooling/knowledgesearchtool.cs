using System.Diagnostics;
using NXAI.Agent.Application.Abstractions;
using NXAI.Agent.Application.Context;
using NXAI.Agent.Application.Knowledge;
using NXAI.Agent.Application.Models;
using NXAI.Agent.Application.Options;
using Microsoft.Extensions.Options;

namespace NXAI.Agent.Application.Tooling;

/// <summary>显式知识检索 Tool；Planner 也可直接调 knowledge.search。</summary>
public sealed class KnowledgeSearchTool(
    IKnowledgeRetriever retriever,
    IUserContextAccessor userContext,
    IOptionsMonitor<AgentOptions> options) : IAgentTool
{
    public string Name => "knowledge.search";
    public string Description => "从企业知识库检索售后/营销/库存FAQ/竞品要点等文档片段";
    public string RequiredPermission => "agent.knowledge.read";
    public IReadOnlyList<string> RequiredSlots => ["query"];

    public async Task<ToolExecutionResult> ExecuteAsync(
        AgentSession session,
        IntentResult intent,
        CancellationToken ct = default)
    {
        var sw = Stopwatch.StartNew();
        var query = intent.Slots.GetValueOrDefault("query")
                    ?? session.Slots.GetValueOrDefault("query")
                    ?? session.Messages.LastOrDefault(m => m.Role == "user")?.Content
                    ?? string.Empty;

        var user = userContext.Current ?? new UserContext();
        var topK = options.CurrentValue.Knowledge.TopK;
        var hits = await retriever.SearchAsync(query, user, topK, ct);
        sw.Stop();

        if (hits.Count == 0)
        {
            return new ToolExecutionResult
            {
                ToolName = Name,
                Success = true,
                ElapsedMs = sw.ElapsedMilliseconds,
                Summary = $"知识库未命中：query={Truncate(query, 80)}",
                Data = new { query, hits }
            };
        }

        return new ToolExecutionResult
        {
            ToolName = Name,
            Success = true,
            ElapsedMs = sw.ElapsedMilliseconds,
            Summary = $"知识库命中 {hits.Count} 条：" + string.Join("；",
                hits.Take(3).Select(h => $"{h.Title}({h.Domain})")),
            Data = new { query, hits }
        };
    }

    private static string Truncate(string s, int max) =>
        string.IsNullOrEmpty(s) ? string.Empty : s.Length <= max ? s : s[..max] + "...";
}
