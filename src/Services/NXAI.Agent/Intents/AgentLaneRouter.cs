using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NXAI.Agent.Application.Capability;
using NXAI.Agent.Application.Models;
using NXAI.Agent.Application.Options;
using NXAI.Agent.Application.Tooling;

namespace NXAI.Agent.Application.Intents;

/// <summary>
/// 粗粒度路由车道：先分流，再进 Knowledge(RAG) 或 Action(Planner→API)。
/// 与细粒度 <see cref="Abstractions.IIntentRouter"/>（旧 Intent/Slots）区分。
/// </summary>
public enum AgentRouteLane
{
    /// <summary>咨询/FAQ/故障说明 → RAG → Reply，不调业务 API。</summary>
    Knowledge = 0,

    /// <summary>用户要求系统执行业务动作 → Planner → Capability → API。</summary>
    Action = 1,

    /// <summary>闲聊/无关 → 直接 Reply，不 RAG、不调 API。</summary>
    Chitchat = 2
}

/// <summary>车道路由结果。</summary>
public sealed class AgentRouteDecision
{
    public required AgentRouteLane Lane { get; init; }

    /// <summary>对外/审计用意图码（knowledge.answer / agent_plan / chitchat）。</summary>
    public required string Intent { get; init; }

    public double Confidence { get; init; }

    /// <summary>内部理由（日志/遥测）。</summary>
    public string Reason { get; init; } = string.Empty;
}

/// <summary>用户消息 → Knowledge | Action | Chitchat。</summary>
public interface IAgentLaneRouter
{
    Task<AgentRouteDecision> RouteAsync(
        AgentSession session,
        string message,
        CancellationToken cancellationToken = default);
}

/// <summary>
/// 车道路由：结构信号 + 能力检索，禁止按业务域叠关键词。
/// <list type="number">
/// <item>闲聊</item>
/// <item>强咨询/故障句式 → Knowledge（优先于能力命中，避免「采购政策怎么办」误进 Action）</item>
/// <item>结构祈使（查/建/改类动词）→ Action</item>
/// <item>能力词法检索命中非 knowledge 业务能力 → Action（新能力靠 Tags/Aliases/Domain 自动生效）</item>
/// <item>兜底 Knowledge</item>
/// </list>
/// </summary>
public sealed class RuleBasedLaneRouter(
    ICapabilityCatalog catalog,
    ICapabilityRetriever capabilityRetriever,
    IOptionsMonitor<AgentOptions> options,
    ILogger<RuleBasedLaneRouter> logger) : IAgentLaneRouter
{
    /// <summary>低于此分视为噪声/兜底，不抬升为 Action。</summary>
    private const double ActionCapabilityMinScore = 1.5;

    public async Task<AgentRouteDecision> RouteAsync(
        AgentSession session,
        string message,
        CancellationToken cancellationToken = default)
    {
        var text = (message ?? string.Empty).Trim();
        if (text.Length == 0)
        {
            return Decision(AgentRouteLane.Chitchat, "chitchat", 0.5, "empty_message");
        }

        if (LooksLikeChitchat(text))
        {
            return Decision(AgentRouteLane.Chitchat, "chitchat", 0.85, "greeting_or_smalltalk");
        }

        // 强咨询优先：政策/怎么办/故障 → Knowledge，即使句中带「采购」等业务词
        if (LooksLikeStrongKnowledge(text))
        {
            return Decision(AgentRouteLane.Knowledge, "knowledge.answer", 0.9, "question_or_symptom");
        }

        // 结构祈使：不写业务域同义词表
        if (LooksLikeStructuralAction(text))
        {
            return Decision(AgentRouteLane.Action, "agent_plan", 0.92, "structural_imperative");
        }

        // 能力检索：命中业务 Capability → Action（扩展能力无需改路由词表）
        var capDecision = await TryRouteByCapabilityAsync(text, cancellationToken);
        if (capDecision is not null)
        {
            return capDecision;
        }

        return Decision(AgentRouteLane.Knowledge, "knowledge.answer", 0.55, "default_knowledge_safe");
    }

    private async Task<AgentRouteDecision?> TryRouteByCapabilityAsync(
        string text,
        CancellationToken cancellationToken)
    {
        var candidates = catalog.ListEnabled();
        if (candidates.Count == 0)
        {
            return null;
        }

        var topK = Math.Clamp(options.CurrentValue.Planner.Retrieval.TopK, 3, 12);
        var retrieved = await capabilityRetriever.RetrieveAsync(
            new CapabilityRetrievalRequest
            {
                Query = text,
                Candidates = candidates,
                TopK = topK,
                ExpandRelated = false,
                MinScore = ActionCapabilityMinScore
            },
            cancellationToken);

        var best = retrieved.Hits
            .Where(h => !IsKnowledgeCapability(h.Capability))
            .Where(h => h.Score >= ActionCapabilityMinScore)
            .Where(h => !string.Equals(h.Reason, "fallback", StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(h => h.Score)
            .FirstOrDefault();

        if (best is null)
        {
            return null;
        }

        logger.LogInformation(
            "Lane via capability hit={Code} score={Score:0.##} reason={Reason}",
            best.Capability.Code, best.Score, best.Reason);

        return Decision(
            AgentRouteLane.Action,
            "agent_plan",
            Math.Clamp(0.7 + Math.Min(best.Score, 5) * 0.04, 0.7, 0.95),
            $"capability_hit:{best.Capability.Code}");
    }

    private static bool IsKnowledgeCapability(AgentCapabilityDefinition cap) =>
        string.Equals(cap.Domain, "knowledge", StringComparison.OrdinalIgnoreCase)
        || cap.Code.StartsWith("knowledge.", StringComparison.OrdinalIgnoreCase);

    private static AgentRouteDecision Decision(
        AgentRouteLane lane, string intent, double confidence, string reason) =>
        new()
        {
            Lane = lane,
            Intent = intent,
            Confidence = confidence,
            Reason = reason
        };

    /// <summary>结构祈使：要求系统做事的通用动词，不含业务域同义词堆叠。</summary>
    private static bool LooksLikeStructuralAction(string text) =>
        ContainsAny(text,
            "查一下", "帮我查", "帮我看看", "帮忙查", "查询一下",
            "创建", "生成", "新建", "提交", "修改", "取消订单", "下单",
            "导出", "同步一下");

    /// <summary>强咨询/故障：明确不该调业务写接口。</summary>
    private static bool LooksLikeStrongKnowledge(string text)
    {
        if (ContainsAny(text,
                "怎么办", "怎么弄", "怎么装", "怎么用", "怎么申请",
                "为什么", "为何", "是否", "能不能", "可以吗", "行吗",
                "多久", "多长时间", "支持吗", "有没有蓝牙",
                "什么意思", "如何", "怎样"))
        {
            return true;
        }

        if ((text.Contains('？') || text.Contains('?'))
            && !LooksLikeStructuralAction(text))
        {
            return true;
        }

        return ContainsAny(text,
            "进水", "进液", "摔坏", "摔落", "私拆", "坏了", "故障", "异常",
            "无法启动", "无法开机", "无法联网", "联网异常", "检测失败", "报错",
            "保修", "质保", "售后", "维修", "退货", "换货", "退换",
            "安装", "使用说明", "说明书", "政策", "规范", "服务范围",
            "优惠券", "满减", "会员", "竞品", "FAQ", "常见问题",
            "蓝牙", "参数", "规格");
    }

    private static bool LooksLikeChitchat(string text) =>
        ContainsAny(text, "你好", "您好", "在吗", "谢谢", "再见", "hello", "hi", "嗨")
        && text.Length <= 20
        && !LooksLikeStructuralAction(text)
        && !LooksLikeStrongKnowledge(text);

    private static bool ContainsAny(string text, params string[] keys) =>
        keys.Any(k => text.Contains(k, StringComparison.OrdinalIgnoreCase));
}
