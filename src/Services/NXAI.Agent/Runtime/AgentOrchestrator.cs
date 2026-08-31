using NXAI.Agent.Application.Abstractions;
using NXAI.Agent.Application.Capability;
using NXAI.Agent.Application.Context;
using NXAI.Agent.Application.Contracts;
using NXAI.Agent.Application.Entities;
using NXAI.Agent.Application.Intents;
using NXAI.Agent.Application.Knowledge;
using NXAI.Agent.Application.Llm;
using NXAI.Agent.Application.Models;
using NXAI.Agent.Application.Options;
using NXAI.Agent.Application.Planning;
using NXAI.Agent.Application.Policy;
using NXAI.Agent.Application.Runtime.Pending;
using NXAI.Agent.Application.Telemetry;
using NXAI.Agent.Application.Tooling;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Diagnostics;
using System.Globalization;

namespace NXAI.Agent.Application.Runtime;

/// <summary>
/// Runtime：先 Lane Router（Knowledge | Action），再进对应分支。
/// Knowledge = RAG → Reply；Action = Retrieve → Plan → Authorize → Execute → Observe。
/// </summary>
public sealed class AgentOrchestrator(
    IAgentSessionStore sessions,
    IAgentLaneRouter laneRouter,
    IIntentRouter intentRouter,
    IAgentPlanner planner,
    IAgentTaskPlanner taskPlanner,
    IProductEntityResolver productResolver,
    ICapabilityRetriever capabilityRetriever,
    IKnowledgeRetriever knowledgeRetriever,
    IToolRegistry tools,
    ICapabilityCatalog capabilities,
    IWorkflowExecutor workflowExecutor,
    IToolResultEvaluator toolResultEvaluator,
    IPermissionPolicy permissionPolicy,
    IApprovalGate approvalGate,
    IAgentAuditStore audit,
    IAgentLlmRuntime llmRuntime,
    IReplyComposer replyComposer,
    IUserContextAccessor userContextAccessor,
    IAgentTurnTelemetry turnTelemetry,
    IPendingTaskDispatcher pendingTasks,
    IOptionsMonitor<AgentOptions> options,
    ILogger<AgentOrchestrator> logger) : IAgentOrchestrator
{
    /// <inheritdoc />
    /// <remarks>
    /// 主路径：LaneRouter → Knowledge(RAG) | Action(Planner…) | Chitchat → Reply；审计落库。
    /// </remarks>
    public async Task<AgentChatResponse> ChatAsync(AgentChatRequest request, CancellationToken ct = default)
    {
        var sw = Stopwatch.StartNew();
        var user = userContextAccessor.Current
                   ?? new UserContext
                   {
                       UserId = request.UserId,
                       TenantId = request.TenantId,
                       PermissionCodes = request.PermissionCodes ?? [],
                       Roles = request.Roles ?? [],
                       AccessToken = request.AccessToken,
                       Confirmed = request.Confirmed,
                       TraceId = Guid.NewGuid().ToString("N")
                   };

        var traceId = string.IsNullOrWhiteSpace(user.TraceId)
            ? Guid.NewGuid().ToString("N")
            : user.TraceId;

        turnTelemetry.Begin(traceId);

        var session = await sessions.GetOrCreateAsync(request.SessionId, user.UserId ?? request.UserId, ct);
        session.Messages.Add(new AgentMessage { Role = "user", Content = request.Message });
        session.Slots["_confirmed"] = user.Confirmed ? "true" : "false";

        using var chatActivity = AgentTelemetry.StartChat(
            traceId,
            session.Id,
            user.UserId ?? session.UserId,
            user.TenantId);

        var toolCalls = new List<AgentToolCallLogDto>();
        var permissionDenied = false;
        var needsApproval = false;

        IntentResult intent;
        string phase;
        string? toolSummary;
        string fallback;
        string knowledgeText = "(无命中知识)";

        try
        {
            // ① 意图/车道路由（先分流，再进 Knowledge 或 Action）
            var route = await laneRouter.RouteAsync(session, request.Message, ct);
            turnTelemetry.SetLane(route.Lane.ToString(), route.Reason);
            turnTelemetry.AddStep("route", route.Lane.ToString(), 0, route.Reason, true);
            chatActivity?.SetTag("agent.route.lane", route.Lane.ToString());
            chatActivity?.SetTag("agent.route.reason", route.Reason);
            chatActivity?.SetTag("agent.route.confidence", route.Confidence);
            logger.LogInformation(
                "Lane route lane={Lane} intent={Intent} conf={Conf:0.##} reason={Reason}",
                route.Lane, route.Intent, route.Confidence, route.Reason);

            switch (route.Lane)
            {
                case AgentRouteLane.Knowledge:
                    (intent, phase, toolSummary, fallback, knowledgeText) =
                        await RunKnowledgeLaneAsync(session, request, user, chatActivity, ct);
                    break;

                case AgentRouteLane.Chitchat:
                    intent = new IntentResult
                    {
                        Intent = route.Intent,
                        Confidence = route.Confidence,
                        ReplyHint = "简短礼貌回应，并说明可查库存/订单或售后政策。"
                    };
                    phase = "chitchat";
                    toolSummary = null;
                    fallback = intent.ReplyHint!;
                    knowledgeText = "(无命中知识)";
                    break;

                case AgentRouteLane.Action:
                default:
                    // Action 车道不自动塞 RAG，避免 Planner context 爆炸；知识问答已在 Knowledge 车道处理
                    knowledgeText = "(无命中知识)";
                    if (options.CurrentValue.Planner.Enabled)
                    {
                        (intent, phase, toolSummary, fallback, permissionDenied, needsApproval) =
                            await RunPlannerLoopAsync(session, request, user, toolCalls, knowledgeText, ct);
                    }
                    else
                    {
                        (intent, phase, toolSummary, fallback, permissionDenied, needsApproval) =
                            await RunLegacyIntentPathAsync(session, request, user, toolCalls, ct);
                    }
                    break;
            }
        }
        catch (Exception ex)
        {
            AgentTelemetry.SetError(chatActivity, ex);
            throw;
        }

        chatActivity?.SetTag(AgentTelemetry.Tags.Phase, phase);
        chatActivity?.SetTag(AgentTelemetry.Tags.Intent, intent.Intent);
        chatActivity?.SetTag(AgentTelemetry.Tags.PermissionDenied, permissionDenied);
        chatActivity?.SetTag(AgentTelemetry.Tags.ApprovalRequired, needsApproval);
        chatActivity?.SetTag("agent.tool_call_count", toolCalls.Count);
        AgentTelemetry.SetOk(chatActivity, !permissionDenied && phase is not ("tool_error" or "denied"));
        turnTelemetry.SetPhase(phase);

        var reply = await replyComposer.ComposeAsync(new ReplyComposeRequest
        {
            Session = session,
            UserMessage = request.Message,
            Intent = intent,
            Phase = phase,
            ToolSummary = toolSummary,
            KnowledgeSummary = knowledgeText,
            FallbackReply = fallback,
            Capabilities = capabilities.ListEnabled().ToList()
        }, ct);

        session.Messages.Add(new AgentMessage { Role = "assistant", Content = reply, Intent = intent.Intent });
        await sessions.SaveAsync(session, ct);

        await audit.AppendAsync(new AgentAuditRecord
        {
            TraceId = traceId,
            SessionId = session.Id,
            UserId = user.UserId ?? session.UserId,
            TenantId = user.TenantId,
            Intent = intent.Intent,
            UserMessage = request.Message,
            AssistantReply = reply,
            PermissionDenied = permissionDenied,
            ApprovalRequired = needsApproval,
            ToolCalls = toolCalls.Select(t => new ToolExecutionResult
            {
                ToolName = t.ToolName,
                Success = t.Success,
                Summary = t.Summary ?? string.Empty,
                ElapsedMs = t.ElapsedMs
            }).ToList()
        }, ct);

        sw.Stop();
        var snap = turnTelemetry.Snapshot(sw.ElapsedMilliseconds);
        turnTelemetry.Clear();

        var analysis = new AgentTurnAnalysisDto(
            snap.TotalElapsedMs,
            snap.Lane,
            snap.LaneReason,
            snap.Phase,
            snap.PromptTokens,
            snap.CompletionTokens,
            snap.TotalTokens,
            snap.Steps
                .Select(s => new AgentAnalysisStepDto(s.Kind, s.Name, s.ElapsedMs, s.Detail, s.Success))
                .Concat(toolCalls.Select(t =>
                    new AgentAnalysisStepDto("tool", t.ToolName, t.ElapsedMs, t.Summary, t.Success)))
                .ToList(),
            snap.LlmCalls.Select(c => new AgentLlmUsageDto(
                c.CallId, c.Profile, c.Model, c.PromptTokens, c.CompletionTokens, c.TotalTokens, c.ElapsedMs)).ToList());

        return new AgentChatResponse(
            session.Id,
            reply,
            intent.Intent,
            intent.Confidence,
            intent.NeedsClarification || string.Equals(phase, "clarify", StringComparison.OrdinalIgnoreCase),
            needsApproval,
            intent.MissingSlots,
            toolCalls,
            traceId,
            user.TenantId,
            user.UserId ?? session.UserId,
            analysis);
    }

    private async Task<(
        IntentResult Intent,
        string Phase,
        string? ToolSummary,
        string Fallback,
        bool PermissionDenied,
        bool NeedsApproval)> RunPlannerLoopAsync(
        AgentSession session,
        AgentChatRequest request,
        UserContext user,
        List<AgentToolCallLogDto> toolCalls,
        string knowledgeText,
        CancellationToken ct)
    {
        var sm = new AgentStateMachine();
        var maxSteps = Math.Clamp(options.CurrentValue.Planner.MaxSteps, 1, 20);
        var retrievalCfg = options.CurrentValue.Planner.Retrieval;
        var observations = new List<AgentPlanObservation>();
        var summaries = new List<string>();
        var permissionDenied = false;
        var needsApproval = false;

        var allowedCaps = capabilities.ListEnabled()
            .Where(c => permissionPolicy.IsAllowedAll(user, c.ResolvePermissions()))
            .ToList();

        sm.Transition(AgentRunState.Retrieve, "permission_filter");

        if (allowedCaps.Count == 0 && capabilities.ListEnabled().Count > 0)
        {
            permissionDenied = true;
            sm.Transition(AgentRunState.Deny, "no_permission");
            sm.Transition(AgentRunState.Reply);
            return (
                new IntentResult
                {
                    Intent = "agent_plan",
                    Confidence = 1,
                    ReplyHint = "权限不足，无法使用业务能力。"
                },
                "denied",
                null,
                "权限不足：当前身份没有可用的业务能力权限。",
                true,
                false);
        }

        // —— 待办任务优先：有挂起则按 Handler 推进，不再重跑 TaskPlan 猜意图 ——
        var pendingReply = PendingTaskState.ClassifyReply(session, request.Message);
        if (pendingReply == PendingTaskState.UserReplyKind.Cancel)
        {
            pendingTasks.Cancel(session);
            sm.Transition(AgentRunState.Reply, "pending_cancelled");
            return (
                new IntentResult
                {
                    Intent = "purchase_create",
                    Confidence = 1,
                    ReplyHint = "已取消当前采购待办。"
                },
                "tool_ok",
                "pending_cancelled",
                "已取消当前采购待办。",
                permissionDenied,
                needsApproval);
        }

        var resumePending =
            (pendingReply is PendingTaskState.UserReplyKind.Affirm
                or PendingTaskState.UserReplyKind.ProvideSlots
                or PendingTaskState.UserReplyKind.SelectOption)
            && PendingTaskState.HasPending(session);

        AgentPlanDecision? pendingForcedDecision = null;
        if (resumePending)
        {
            session.Slots["_task_intent"] = PendingTaskState.GetKind(session) ?? PendingTaskState.KindPurchaseCreate;

            // 仅最终确认的 Affirm 才放行 ConfirmRequired；补槽/选商不抬确认
            if (pendingReply == PendingTaskState.UserReplyKind.Affirm
                && string.Equals(
                    PendingTaskState.GetStep(session),
                    PendingTaskState.StepAwaitFinalConfirm,
                    StringComparison.OrdinalIgnoreCase))
            {
                PendingTaskSnapshot.MarkWriteConfirmed(session);
                user = WithConfirmed(user, confirmed: true);
                userContextAccessor.Current = user;
            }

            var replyKind = (PendingTaskReplyKind)(int)pendingReply;
            if (pendingTasks.TryPlan(session, replyKind, allowedCaps, out var pendingDecision))
            {
                pendingForcedDecision = pendingDecision;
            }

            turnTelemetry.AddStep(
                "pending",
                PendingTaskState.GetStep(session) ?? PendingTaskState.StepAwaitConfirm,
                0,
                $"resume kind={PendingTaskState.GetKind(session)} reply={pendingReply}",
                true);
        }
        else
        {
            // 用户开启新的库存查询等：清掉旧待办，避免串单
            if (PendingTaskState.HasPending(session)
                && LooksLikeInventoryCheck(request.Message))
            {
                pendingTasks.Cancel(session);
            }

            var taskPlan = await taskPlanner.CreatePlanAsync(session, request.Message, ct);
            ApplyTaskPlanToSession(session, taskPlan);
            turnTelemetry.AddStep(
                "task_plan",
                taskPlan.Intent,
                0,
                $"entities=[{string.Join(",", taskPlan.Entities.Select(kv => $"{kv.Key}={kv.Value}"))}] steps=[{string.Join("→", taskPlan.SuggestedSteps)}]",
                true);

            if (taskPlan.Entities.TryGetValue("product", out var productName)
                && !string.IsNullOrWhiteSpace(productName)
                && !session.Slots.ContainsKey("productId")
                && !session.Slots.ContainsKey("materialId"))
            {
                sm.Transition(AgentRunState.Plan, "resolve_product");
                var resolved = await productResolver.ResolveAsync(session, productName, ct);
                toolCalls.Add(new AgentToolCallLogDto(
                    "entity.product.resolve",
                    resolved.Success,
                    resolved.Summary ?? resolved.Question,
                    0));
                turnTelemetry.AddStep(
                    "resolve",
                    "product",
                    0,
                    resolved.Success
                        ? $"id={resolved.ProductId ?? resolved.MaterialId} name={resolved.Name} conf={resolved.Confidence:0.##}"
                        : resolved.Question,
                    resolved.Success);

                if (resolved.NeedConfirm)
                {
                    var optionsText = resolved.Options.Count == 0
                        ? string.Empty
                        : "\n" + string.Join("\n", resolved.Options.Select((o, i) =>
                            $"{i + 1}. {o.Name}" + (string.IsNullOrWhiteSpace(o.Sku) ? "" : $"（{o.Sku}）")));
                    sm.Transition(AgentRunState.Clarify, "product_ambiguous");
                    sm.Transition(AgentRunState.Reply);
                    return (
                        new IntentResult
                        {
                            Intent = taskPlan.Intent,
                            Confidence = taskPlan.Confidence,
                            ForceClarification = true,
                            ReplyHint = (resolved.Question ?? "请确认商品") + optionsText,
                            MissingSlots = ["product"]
                        },
                        "clarify",
                        JoinSummaries(summaries),
                        (resolved.Question ?? "请确认商品") + optionsText,
                        permissionDenied,
                        needsApproval);
                }

                if (resolved.Success)
                {
                    ApplyProductResolveToSession(session, resolved);
                }
                else
                {
                    sm.Transition(AgentRunState.Clarify, "product_unresolved");
                    sm.Transition(AgentRunState.Reply);
                    return (
                        new IntentResult
                        {
                            Intent = taskPlan.Intent,
                            Confidence = taskPlan.Confidence,
                            ForceClarification = true,
                            ReplyHint = resolved.Question ?? "未能解析商品。",
                            MissingSlots = ["product"]
                        },
                        "clarify",
                        JoinSummaries(summaries),
                        resolved.Question ?? "未能解析商品。",
                        permissionDenied,
                        needsApproval);
                }
            }
        }

        // 待办 Handler 已给出 clarify（如最终确认文案 / 选供应商）：本轮直接回复
        if (pendingForcedDecision is not null
            && string.Equals(pendingForcedDecision.Action, "clarify", StringComparison.OrdinalIgnoreCase))
        {
            var q = pendingForcedDecision.Question ?? "请确认下一步。";
            sm.Transition(AgentRunState.Clarify, pendingForcedDecision.Reason ?? "pending");
            sm.Transition(AgentRunState.Reply);
            return (
                new IntentResult
                {
                    Intent = PendingTaskState.GetKind(session) ?? "agent_plan",
                    Confidence = 1,
                    ForceClarification = true,
                    ReplyHint = q
                },
                "clarify",
                JoinSummaries(summaries),
                q,
                permissionDenied,
                needsApproval);
        }

        for (var step = 0; step < maxSteps; step++)
        {
            // 任一步已鉴权失败：立即结束，禁止再调 Planner（省掉十几秒 LLM + 乱 clarify）
            if (TryGetAuthTerminal(observations, out var authPhase, out var authFallback))
            {
                logger.LogWarning("Action lane stop on auth failure step={Step}", step);
                sm.Transition(AgentRunState.Reply, authPhase);
                return (
                    new IntentResult
                    {
                        Intent = "agent_plan",
                        Confidence = 1,
                        ReplyHint = authFallback
                    },
                    authPhase,
                    JoinSummaries(summaries) ?? authFallback,
                    authFallback,
                    permissionDenied,
                    needsApproval);
            }

            // 回到 Retrieve：Observe 后继续，或 Plan 空转后再检索
            if (sm.State == AgentRunState.Observe || sm.State == AgentRunState.Plan)
            {
                sm.Transition(AgentRunState.Retrieve, $"step_{step}");
            }

            IReadOnlyList<AgentCapabilityDefinition> planTools;
            if (retrievalCfg.Enabled)
            {
                using var retrieveActivity = AgentTelemetry.StartState("retrieve", step);
                var keep = observations.Select(o => o.Tool).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
                var retrieved = await capabilityRetriever.RetrieveAsync(new CapabilityRetrievalRequest
                {
                    Query = request.Message,
                    Candidates = allowedCaps,
                    KeepCodes = keep,
                    TopK = retrievalCfg.TopK,
                    ExpandRelated = retrievalCfg.ExpandRelated,
                    MinScore = retrievalCfg.MinScore
                }, ct);
                planTools = retrieved.Tools;
                retrieveActivity?.SetTag(AgentTelemetry.Tags.RetrieveHitCount, planTools.Count);
                retrieveActivity?.SetTag(AgentTelemetry.Tags.RetrieveCandidateCount, retrieved.CandidateCount);
                AgentTelemetry.SetOk(retrieveActivity, planTools.Count > 0);
                logger.LogInformation(
                    "State={State} retrieved {Count}/{Cand} tools for planner: [{Tools}]",
                    sm.State,
                    planTools.Count,
                    retrieved.CandidateCount,
                    string.Join(",", planTools.Select(t => t.Code)));
            }
            else
            {
                planTools = allowedCaps;
            }

            if (planTools.Count == 0)
            {
                sm.Transition(AgentRunState.Clarify, "empty_retrieve");
                sm.Transition(AgentRunState.Reply);
                return (
                    new IntentResult
                    {
                        Intent = "agent_plan",
                        Confidence = 1,
                        ForceClarification = true,
                        ReplyHint = "暂时找不到匹配的业务能力，请换一种说法。"
                    },
                    "clarify",
                    JoinSummaries(summaries),
                    "暂时找不到匹配的业务能力，请换一种说法（例如：查 SKU1001 库存）。",
                    permissionDenied,
                    needsApproval);
            }

            sm.Transition(AgentRunState.Plan, $"tools={planTools.Count}");
            AgentPlanDecision decision;
            using (var planActivity = AgentTelemetry.StartState("plan", step))
            {
                planActivity?.SetTag("agent.plan.tool_count", planTools.Count);

                // 强制编排必须看 _task_intent：采购意图禁止再劫持成查库存。
                if (observations.Count > 0
                    && IsInventoryTaskIntent(session, request.Message)
                    && TryFinishAfterInventoryFacts(session, observations, summaries, out var finishedAfterInv))
                {
                    decision = finishedAfterInv;
                    planActivity?.SetTag("agent.plan.forced", "finish_after_inventory");
                    logger.LogInformation(
                        "Plan bypass LLM → finish after inventory facts summary={Summary}",
                        TruncateForLog(finishedAfterInv.Reason, 160));
                }
                else if (observations.Count > 0
                         && PendingTaskState.HasPending(session)
                         && pendingTasks.TryAfterTool(
                             session, allowedCaps, observations, summaries, out var afterPending))
                {
                    decision = afterPending;
                    planActivity?.SetTag("agent.plan.forced", afterPending.Tool ?? afterPending.Action);
                    logger.LogInformation(
                        "Plan bypass LLM → pending after-tool action={Action} tool={Tool}",
                        afterPending.Action, afterPending.Tool ?? "-");
                }
                else if (observations.Count == 0 && pendingForcedDecision is not null)
                {
                    decision = pendingForcedDecision;
                    pendingForcedDecision = null; // 只用一次
                    planActivity?.SetTag("agent.plan.forced", decision.Tool ?? decision.Action);
                    logger.LogInformation(
                        "Plan bypass LLM → pending forced action={Action} tool={Tool}",
                        decision.Action, decision.Tool ?? "-");
                }
                else if (observations.Count == 0
                         && IsPurchaseTaskIntent(session, request.Message)
                         && pendingTasks.TryPlan(
                             session, PendingTaskReplyKind.Affirm, allowedCaps, out var forcedPurchase))
                {
                    decision = forcedPurchase;
                    planActivity?.SetTag("agent.plan.forced", forcedPurchase.Tool ?? forcedPurchase.Action);
                    logger.LogInformation(
                        "Plan bypass LLM → purchase advance action={Action} tool={Tool}",
                        forcedPurchase.Action, forcedPurchase.Tool ?? "-");
                }
                else if (observations.Count == 0
                    && IsInventoryTaskIntent(session, request.Message)
                    && TryForceInventoryQuery(request.Message, session, allowedCaps, out var forcedInventory))
                {
                    decision = forcedInventory;
                    planActivity?.SetTag("agent.plan.forced", "inventory.query");
                    logger.LogInformation(
                        "Plan bypass LLM → inventory.query keywords={Keywords} productId={ProductId}",
                        forcedInventory.Arguments.GetValueOrDefault("keywords"),
                        forcedInventory.Arguments.GetValueOrDefault("productId") ?? "-");
                }
                else
                {
                    decision = await planner.NextAsync(
                        session, request.Message, planTools, observations, knowledgeText, ct);
                }

                planActivity?.SetTag(AgentTelemetry.Tags.Action, decision.Action);
                if (!string.IsNullOrWhiteSpace(decision.Tool))
                {
                    planActivity?.SetTag(AgentTelemetry.Tags.Capability, decision.Tool);
                }

                AgentTelemetry.SetOk(planActivity, true);
            }

            var action = decision.Action.Trim().ToLowerInvariant();

            if (action == "clarify")
            {
                // Planner 在鉴权失败后常乱 clarify；有失败摘要时以事实为准结束
                if (TryGetAuthTerminal(observations, out var authPhase2, out var authFallback2))
                {
                    sm.Transition(AgentRunState.Reply, authPhase2);
                    return (
                        new IntentResult { Intent = "agent_plan", Confidence = 1, ReplyHint = authFallback2 },
                        authPhase2,
                        JoinSummaries(summaries) ?? authFallback2,
                        authFallback2,
                        permissionDenied,
                        needsApproval);
                }

                // Planner 超时/失败时也会 clarify：优先抢救采购续写，其次抢救已有工具事实
                if (observations.Count == 0
                    && IsPurchaseTaskIntent(session, request.Message)
                    && pendingTasks.TryPlan(
                        session, PendingTaskReplyKind.Affirm, allowedCaps, out var purchaseRescue))
                {
                    logger.LogInformation(
                        "Clarify rescued by purchase advance action={Action} tool={Tool}",
                        purchaseRescue.Action, purchaseRescue.Tool ?? "-");
                    decision = purchaseRescue;
                    action = decision.Action.Trim().ToLowerInvariant();
                    // 不 return：落入下方对 call_tool/clarify/confirm 的统一处理
                }
                else if (TryFinishAfterInventoryFacts(session, observations, summaries, out var rescueFinish)
                    || TryFinishFromSuccessfulObservations(observations, summaries, out rescueFinish))
                {
                    logger.LogInformation(
                        "Clarify rescued by tool facts reason={Reason}",
                        decision.Reason ?? "-");
                    sm.Transition(AgentRunState.Reply, "tool_ok");
                    var rescueText = rescueFinish.Reason ?? JoinSummaries(summaries)!;
                    return (
                        new IntentResult
                        {
                            Intent = "agent_plan",
                            Confidence = 1,
                            ReplyHint = rescueText
                        },
                        "tool_ok",
                        JoinSummaries(summaries) ?? rescueText,
                        rescueText,
                        permissionDenied,
                        needsApproval);
                }

                if (action == "clarify")
                {
                    sm.Transition(AgentRunState.Clarify, decision.Reason);
                    sm.Transition(AgentRunState.Reply);
                    return (
                        new IntentResult
                        {
                            Intent = "agent_plan",
                            Confidence = 1,
                            ForceClarification = true,
                            ReplyHint = decision.Question,
                            Slots = decision.Arguments
                        },
                        "clarify",
                        JoinSummaries(summaries),
                        decision.Question ?? "请再补充一点信息。",
                        permissionDenied,
                        needsApproval);
                }
            }

            if (action == "confirm")
            {
                sm.Transition(AgentRunState.Confirm, decision.Reason);
                sm.Transition(AgentRunState.Reply);
                needsApproval = true;
                return (
                    new IntentResult
                    {
                        Intent = "agent_plan",
                        Confidence = 1,
                        ReplyHint = decision.Question
                    },
                    "approval",
                    JoinSummaries(summaries),
                    decision.Question ?? "该操作需要确认后再执行。",
                    permissionDenied,
                    true);
            }

            if (action == "finish")
            {
                var okSummary = JoinSummaries(summaries);
                var hasKnowledge = !string.IsNullOrWhiteSpace(knowledgeText)
                                   && !knowledgeText.Contains("(无命中知识)", StringComparison.Ordinal);
                // 确定性 finish（如库存+采购结论）写在 Reason，优先于纯工具摘要
                var userFacing = !string.IsNullOrWhiteSpace(decision.Reason)
                                 && (string.IsNullOrWhiteSpace(okSummary)
                                     || decision.Reason!.Contains("结论：", StringComparison.Ordinal)
                                     || (okSummary is not null
                                         && decision.Reason.Contains(okSummary, StringComparison.Ordinal)))
                    ? decision.Reason!
                    : okSummary
                      ?? (hasKnowledge
                          ? "根据知识库相关说明回答。"
                          : (decision.Reason ?? "好的。"));
                sm.Transition(AgentRunState.Reply, "finish");
                return (
                    new IntentResult
                    {
                        Intent = "agent_plan",
                        Confidence = 1,
                        Slots = decision.Arguments,
                        ReplyHint = userFacing
                    },
                    summaries.Count > 0 ? "tool_ok" : hasKnowledge ? "tool_ok" : "chitchat",
                    okSummary ?? (hasKnowledge ? "已参考知识库片段作答。" : null),
                    userFacing,
                    permissionDenied,
                    needsApproval);
            }

            if (action != "call_tool" || string.IsNullOrWhiteSpace(decision.Tool))
            {
                continue;
            }

            // 硬约束：同参已成功 / 鉴权失败 / 同参已失败 → 禁止再 call_tool
            if (TryStopDeadLoop(observations, decision, out var stopPhase, out var stopFallback))
            {
                if (string.Equals(stopPhase, "already_answered", StringComparison.Ordinal))
                {
                    logger.LogInformation(
                        "Planner stop: tool={Tool} already succeeded with same args",
                        decision.Tool);
                }
                else
                {
                    logger.LogWarning(
                        "Planner dead-loop stopped: tool={Tool} phase={Phase}",
                        decision.Tool, stopPhase);
                }

                sm.Transition(AgentRunState.Reply, stopPhase);
                var phaseOut = string.Equals(stopPhase, "already_answered", StringComparison.Ordinal)
                    ? "tool_ok"
                    : stopPhase;
                return (
                    new IntentResult
                    {
                        Intent = "agent_plan",
                        Confidence = 1,
                        ReplyHint = stopFallback
                    },
                    phaseOut,
                    JoinSummaries(summaries) ?? stopFallback,
                    stopFallback,
                    permissionDenied,
                    needsApproval);
            }

            sm.Transition(AgentRunState.Authorize, decision.Tool);
            var cap = capabilities.FindByCode(decision.Tool!);
            var requiredPerms = cap?.ResolvePermissions() ?? [];

            if (cap is null
                || !allowedCaps.Any(c => string.Equals(c.Code, cap.Code, StringComparison.OrdinalIgnoreCase)))
            {
                if (cap is not null && !permissionPolicy.IsAllowedAll(user, requiredPerms))
                {
                    permissionDenied = true;
                    sm.Transition(AgentRunState.Deny, string.Join(",", requiredPerms));
                    sm.Transition(AgentRunState.Reply);
                    return (
                        new IntentResult { Intent = "agent_plan", Confidence = 1 },
                        "denied",
                        JoinSummaries(summaries),
                        $"权限不足：需要 `{string.Join(" + ", requiredPerms)}`。",
                        true,
                        needsApproval);
                }

                observations.Add(new AgentPlanObservation
                {
                    Tool = decision.Tool!,
                    Success = false,
                    Error = "unknown_capability",
                    Summary = $"能力 {decision.Tool} 不存在或不可用"
                });
                sm.Transition(AgentRunState.Observe, "unknown_tool");
                continue;
            }

            if (!permissionPolicy.IsAllowedAll(user, requiredPerms))
            {
                permissionDenied = true;
                sm.Transition(AgentRunState.Deny, string.Join(",", requiredPerms));
                sm.Transition(AgentRunState.Reply);
                return (
                    new IntentResult { Intent = "agent_plan", Confidence = 1 },
                    "denied",
                    JoinSummaries(summaries),
                    $"权限不足：需要 `{string.Join(" + ", requiredPerms)}`。",
                    true,
                    needsApproval);
            }

            var approval = approvalGate.Evaluate(cap.ConfirmRequired, user);
            // 仅 Pending 最终确认抬升的 _confirmed 可旁路 ConfirmRequired
            if (!approval.Allowed
                && cap.ConfirmRequired
                && PendingTaskSnapshot.IsWriteConfirmed(session))
            {
                approval = new ApprovalDecision(true, null);
            }

            if (!approval.Allowed)
            {
                needsApproval = true;
                sm.Transition(AgentRunState.Confirm, "policy");
                sm.Transition(AgentRunState.Reply);
                return (
                    new IntentResult { Intent = "agent_plan", Confidence = 1 },
                    "approval",
                    JoinSummaries(summaries),
                    approval.Message
                    ?? "该操作需要确认。请回复「确认创建」继续。",
                    permissionDenied,
                    true);
            }

            foreach (var (k, v) in decision.Arguments)
            {
                if (!string.IsNullOrWhiteSpace(v))
                {
                    var value = v.Trim();
                    if (string.Equals(k, "keywords", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(k, "keyword", StringComparison.OrdinalIgnoreCase))
                    {
                        value = SanitizeProductKeywords(value);
                    }

                    if (!string.IsNullOrWhiteSpace(value))
                    {
                        session.Slots[k] = value;
                        decision.Arguments[k] = value;
                    }
                }
            }

            var entryKind = cap.Entry?.Kind?.Trim().ToLowerInvariant() ?? "tool";
            var toolCode = string.Equals(entryKind, "tool", StringComparison.OrdinalIgnoreCase)
                           && !string.IsNullOrWhiteSpace(cap.Entry?.Target)
                ? cap.Entry!.Target.Trim()
                : cap.Code;

            sm.Transition(AgentRunState.Execute, cap.Code);
            using var execActivity = AgentTelemetry.StartState("execute", step);
            execActivity?.SetTag(AgentTelemetry.Tags.Capability, cap.Code);
            execActivity?.SetTag("agent.entry.kind", entryKind);

            if (string.Equals(entryKind, "workflow", StringComparison.OrdinalIgnoreCase))
            {
                var wfCode = cap.Entry?.Target?.Trim() ?? string.Empty;
                var workflow = options.CurrentValue.Workflows.FirstOrDefault(w =>
                    w.Enabled && string.Equals(w.Code, wfCode, StringComparison.OrdinalIgnoreCase));
                if (workflow is null)
                {
                    observations.Add(new AgentPlanObservation
                    {
                        Tool = cap.Code,
                        Success = false,
                        Error = "workflow_missing",
                        Summary = $"业务能力 {cap.Code} 绑定的工作流 {wfCode} 不存在"
                    });
                    sm.Transition(AgentRunState.Observe, "workflow_missing");
                    continue;
                }

                execActivity?.SetTag(AgentTelemetry.Tags.Tool, wfCode);
                var wfResult = await workflowExecutor.ExecuteAsync(
                    workflow, session, decision.Arguments, ct);
                execActivity?.SetTag("agent.tool.success", wfResult.Success);
                execActivity?.SetTag("agent.tool.elapsed_ms", wfResult.ElapsedMs);
                AgentTelemetry.SetOk(execActivity, wfResult.Success);
                toolCalls.AddRange(wfResult.StepLogs);
                toolCalls.Add(new AgentToolCallLogDto(cap.Code, wfResult.Success, wfResult.Summary, wfResult.ElapsedMs));

                // ★ Tool Result Evaluator：空结果/鉴权/失败 → 确定性相位，不再进 Planner/Reply LLM 编造
                var wfEval = toolResultEvaluator.EvaluateWorkflow(wfResult);
                logger.LogInformation(
                    "ToolResultEvaluator workflow={Wf} kind={Kind} phase={Phase}",
                    wfCode, wfEval.Kind, wfEval.Phase);

                if (!wfEval.AllowLlmReply)
                {
                    observations.Add(new AgentPlanObservation
                    {
                        Tool = cap.Code,
                        Success = false,
                        Summary = wfResult.Summary,
                        Preview = wfResult.Summary,
                        Error = wfResult.Error ?? wfEval.Kind.ToString(),
                        HttpStatusCode = wfResult.HttpStatusCode,
                        ErrorKind = wfResult.ErrorKind ?? wfEval.Kind.ToString().ToLowerInvariant(),
                        Arguments = new Dictionary<string, string>(decision.Arguments, StringComparer.OrdinalIgnoreCase)
                    });
                    sm.Transition(AgentRunState.Observe, wfEval.Phase);
                    if (wfEval.Kind == ToolResultKind.Empty)
                    {
                        sm.Transition(AgentRunState.Clarify, "empty");
                    }

                    sm.Transition(AgentRunState.Reply, wfEval.Phase);
                    return (
                        new IntentResult
                        {
                            Intent = "agent_plan",
                            Confidence = 1,
                            ForceClarification = wfEval.Kind == ToolResultKind.Empty,
                            ReplyHint = wfEval.UserMessage
                        },
                        wfEval.Phase,
                        wfResult.Summary,
                        wfEval.UserMessage,
                        permissionDenied,
                        needsApproval);
                }

                summaries.Add(wfResult.Summary);
                observations.Add(new AgentPlanObservation
                {
                    Tool = cap.Code,
                    Success = true,
                    Summary = wfResult.Summary,
                    Preview = wfResult.Summary,
                    Arguments = new Dictionary<string, string>(decision.Arguments, StringComparer.OrdinalIgnoreCase)
                });
                sm.Transition(AgentRunState.Observe, "ok");
                continue;
            }

            var tool = tools.FindByCode(toolCode);
            if (tool is null)
            {
                observations.Add(new AgentPlanObservation
                {
                    Tool = cap.Code,
                    Success = false,
                    Error = "no_tool",
                    Summary = $"能力 {cap.Code} 无法执行（tool={toolCode}）"
                });
                sm.Transition(AgentRunState.Observe, "no_tool");
                continue;
            }

            var intentForTool = new IntentResult
            {
                Intent = cap.IntentCode ?? toolCode,
                Confidence = 1,
                Slots = new Dictionary<string, string>(decision.Arguments, StringComparer.OrdinalIgnoreCase)
            };

            execActivity?.SetTag(AgentTelemetry.Tags.Tool, toolCode);
            var exec = await tool.ExecuteAsync(session, intentForTool, ct);
            execActivity?.SetTag("agent.tool.success", exec.Success);
            execActivity?.SetTag("agent.tool.elapsed_ms", exec.ElapsedMs);
            AgentTelemetry.SetOk(execActivity, exec.Success);
            toolCalls.Add(new AgentToolCallLogDto(exec.ToolName, exec.Success, exec.Summary, exec.ElapsedMs));

            var toolEval = toolResultEvaluator.EvaluateTool(exec);
            logger.LogInformation(
                "ToolResultEvaluator tool={Tool} kind={Kind} phase={Phase}",
                cap.Code, toolEval.Kind, toolEval.Phase);

            if (!toolEval.AllowLlmReply)
            {
                observations.Add(new AgentPlanObservation
                {
                    Tool = cap.Code,
                    Success = false,
                    Summary = exec.Summary,
                    Preview = ExtractPreview(exec.Data),
                    Error = exec.Error ?? toolEval.Kind.ToString(),
                    HttpStatusCode = exec.HttpStatusCode,
                    ErrorKind = exec.Success ? null : ClassifyError(exec.Error, exec.HttpStatusCode),
                    Arguments = new Dictionary<string, string>(decision.Arguments, StringComparer.OrdinalIgnoreCase)
                });
                sm.Transition(AgentRunState.Observe, toolEval.Phase);
                if (toolEval.Kind == ToolResultKind.Empty)
                {
                    sm.Transition(AgentRunState.Clarify, "empty");
                }

                sm.Transition(AgentRunState.Reply, toolEval.Phase);
                return (
                    new IntentResult
                    {
                        Intent = "agent_plan",
                        Confidence = 1,
                        ForceClarification = toolEval.Kind == ToolResultKind.Empty,
                        ReplyHint = toolEval.UserMessage
                    },
                    toolEval.Phase,
                    exec.Summary,
                    toolEval.UserMessage,
                    permissionDenied,
                    needsApproval);
            }

            summaries.Add(exec.Summary);
            if (string.Equals(cap.Code, "purchase.price.compare", StringComparison.OrdinalIgnoreCase))
            {
                PurchaseCreatePendingHandler.BindPriceCompareData(session, exec.Data);
            }

            observations.Add(new AgentPlanObservation
            {
                Tool = cap.Code,
                Success = true,
                Summary = exec.Summary,
                Preview = ExtractPreview(exec.Data),
                Arguments = new Dictionary<string, string>(decision.Arguments, StringComparer.OrdinalIgnoreCase)
            });
            if (cap.Code.StartsWith("purchase.order.create", StringComparison.OrdinalIgnoreCase))
            {
                PendingTaskState.Clear(session);
            }
            sm.Transition(AgentRunState.Observe, "ok");
        }

        var finalSummary = JoinSummaries(summaries);
        if (sm.State is not AgentRunState.Reply and not AgentRunState.Done)
        {
            // Observe/Plan 等 → Reply；非法则直接记日志
            try
            {
                if (sm.State == AgentRunState.Observe)
                {
                    sm.Transition(AgentRunState.Retrieve, "max_steps");
                    sm.Transition(AgentRunState.Plan, "max_steps");
                }

                if (sm.State == AgentRunState.Plan)
                {
                    sm.Transition(AgentRunState.Reply, "max_steps");
                }
                else if (sm.State == AgentRunState.Retrieve)
                {
                    sm.Transition(AgentRunState.Plan, "max_steps");
                    sm.Transition(AgentRunState.Reply, "max_steps");
                }
            }
            catch (Exception ex)
            {
                logger.LogDebug(ex, "State machine end transition skipped from {State}", sm.State);
            }
        }

        logger.LogInformation("Agent state history: {History}",
            string.Join(" → ", sm.History.Select(h => $"{h.From}->{h.To}")));

        return (
            new IntentResult { Intent = "agent_plan", Confidence = 1 },
            summaries.Count > 0 ? "tool_ok" : "tool_error",
            finalSummary,
            string.IsNullOrWhiteSpace(finalSummary)
                ? "已达到编排步数上限，请把问题说得更具体一些。"
                : finalSummary,
            permissionDenied,
            needsApproval);
    }

    private async Task<(
        IntentResult Intent,
        string Phase,
        string? ToolSummary,
        string Fallback,
        bool PermissionDenied,
        bool NeedsApproval)> RunLegacyIntentPathAsync(
        AgentSession session,
        AgentChatRequest request,
        UserContext user,
        List<AgentToolCallLogDto> toolCalls,
        CancellationToken ct)
    {
        var intent = await intentRouter.RouteAsync(session, request.Message, ct);
        var permissionDenied = false;
        var needsApproval = false;

        var threshold = llmRuntime.ConfidenceThreshold;
        var lowConfidence = intent.Confidence > 0 && intent.Confidence < threshold;
        var isChitchat = string.Equals(intent.Intent, "chitchat", StringComparison.OrdinalIgnoreCase);
        var isUnknown = string.Equals(intent.Intent, AgentIntents.Unknown, StringComparison.OrdinalIgnoreCase)
                        || string.IsNullOrWhiteSpace(intent.Intent);

        string phase;
        string? toolSummary = null;
        string fallback;

        if (isUnknown)
        {
            phase = "unknown";
            fallback = intent.ReplyHint
                       ?? "我可以帮你查库存、查订单履约、看低库存预警。请用业务问题描述。";
        }
        else if (isChitchat)
        {
            phase = "chitchat";
            fallback = intent.ReplyHint
                       ?? "我是进销存/履约助手，可以帮你查库存、订单状态或低库存预警。";
        }
        else if (lowConfidence || intent.NeedsClarification)
        {
            phase = "clarify";
            fallback = !string.IsNullOrWhiteSpace(intent.ReplyHint)
                ? intent.ReplyHint!
                : BuildClarificationFallback(intent);
        }
        else
        {
            var cap = capabilities.FindByIntent(intent.Intent);
            var tool = tools.FindByIntent(intent.Intent);
            var requiredPerms = cap?.ResolvePermissions()
                ?? (string.IsNullOrWhiteSpace(tool?.RequiredPermission)
                    ? []
                    : new[] { tool!.RequiredPermission });
            var requiredPermissionLabel = requiredPerms.Count == 0
                ? string.Empty
                : string.Join(" + ", requiredPerms);

            if (tool is null)
            {
                phase = "no_tool";
                fallback = $"已识别你的需求，但尚未配置对应能力（{intent.Intent}）。";
            }
            else if (!permissionPolicy.IsAllowedAll(user, requiredPerms))
            {
                permissionDenied = true;
                phase = "denied";
                fallback = $"权限不足：需要 `{requiredPermissionLabel}`。";
            }
            else
            {
                var confirmRequired = cap?.ConfirmRequired == true
                    || (tool is HttpCapabilityTool httpTool && httpTool.ConfirmRequired);
                var approval = approvalGate.Evaluate(confirmRequired, user);
                if (!approval.Allowed)
                {
                    needsApproval = true;
                    phase = "approval";
                    fallback = approval.Message ?? "该操作需要确认后再执行。";
                }
                else
                {
                    var exec = await tool.ExecuteAsync(session, intent, ct);
                    toolCalls.Add(new AgentToolCallLogDto(exec.ToolName, exec.Success, exec.Summary, exec.ElapsedMs));
                    toolSummary = exec.Summary;
                    if (exec.Success)
                    {
                        phase = "tool_ok";
                        fallback = exec.Summary;
                    }
                    else
                    {
                        phase = "tool_error";
                        fallback = $"查询失败：{exec.Error ?? "unknown"}";
                    }
                }
            }
        }

        return (intent, phase, toolSummary, fallback, permissionDenied, needsApproval);
    }

    /// <summary>
    /// 库存查询已成功：仅库存类意图才 finish；采购意图不得被此路径截断。
    /// </summary>
    private static bool TryFinishAfterInventoryFacts(
        AgentSession session,
        IReadOnlyList<AgentPlanObservation> observations,
        List<string> summaries,
        out AgentPlanDecision decision)
    {
        decision = null!;
        if (IsPurchaseTaskIntent(session, message: null))
        {
            return false;
        }

        var inv = observations.LastOrDefault(o =>
            o.Success
            && (string.Equals(o.Tool, "inventory.query", StringComparison.OrdinalIgnoreCase)
                || string.Equals(o.Tool, "inventory.balances.query", StringComparison.OrdinalIgnoreCase)));
        if (inv is null)
        {
            return false;
        }

        var fact = JoinSummaries(summaries);
        if (string.IsNullOrWhiteSpace(fact))
        {
            fact = inv.Summary;
        }

        var reply = BuildInventoryPurchaseReply(session, fact!);
        decision = new AgentPlanDecision
        {
            Action = "finish",
            Reason = reply
        };
        return true;
    }

    private static bool TryFinishFromSuccessfulObservations(
        IReadOnlyList<AgentPlanObservation> observations,
        List<string> summaries,
        out AgentPlanDecision decision)
    {
        decision = null!;
        if (!observations.Any(o => o.Success))
        {
            return false;
        }

        var fact = JoinSummaries(summaries);
        if (string.IsNullOrWhiteSpace(fact))
        {
            fact = observations.Last(o => o.Success).Summary;
        }

        if (string.IsNullOrWhiteSpace(fact))
        {
            return false;
        }

        decision = new AgentPlanDecision
        {
            Action = "finish",
            Reason = fact
        };
        return true;
    }

    private static string BuildInventoryPurchaseReply(AgentSession session, string inventoryFact)
    {
        session.Slots.TryGetValue("_resolved_product", out var name);
        session.Slots.TryGetValue("qtyOnHand", out var qtyRaw);
        session.Slots.TryGetValue("minStock", out var minRaw);
        session.Slots.TryGetValue("purchaseQuantity", out var buyRaw);
        session.Slots.TryGetValue("_task_intent", out var intent);

        var subject = string.IsNullOrWhiteSpace(name) ? "该商品" : name!.Trim();
        if (!decimal.TryParse(qtyRaw, NumberStyles.Number, CultureInfo.InvariantCulture, out var qty))
        {
            _ = decimal.TryParse(qtyRaw, out qty);
        }

        var hasMin = decimal.TryParse(minRaw, NumberStyles.Number, CultureInfo.InvariantCulture, out var minStock)
                     || decimal.TryParse(minRaw, out minStock);
        var hasBuy = decimal.TryParse(buyRaw, NumberStyles.Number, CultureInfo.InvariantCulture, out var buyQty)
                     || decimal.TryParse(buyRaw, out buyQty);

        // 用户只说「低于 N 帮我采购」未给数量：默认补到阈值
        if (!hasBuy && hasMin && qty < minStock)
        {
            buyQty = Math.Max(minStock - qty, 1m);
            hasBuy = true;
            session.Slots["purchaseQuantity"] = buyQty.ToString("0.##", CultureInfo.InvariantCulture);
        }

        var isPurchaseCheck = string.Equals(intent, "inventory_purchase_check", StringComparison.OrdinalIgnoreCase)
                              || (hasMin && hasBuy);

        if (!isPurchaseCheck)
        {
            return inventoryFact;
        }

        if (hasMin && qty < minStock)
        {
            PendingTaskState.ArmPurchaseAfterLowStock(session);
            var buyText = hasBuy ? buyQty.ToString("0.##") : "适量";
            return $"{inventoryFact}\n结论：{subject} 现存 {qty:0.##}，低于阈值 {minStock:0.##}，建议采购 {buyText}。"
                   + "已挂起采购待办：请直接回复「创建草稿」或「确认」继续（也可「取消」）。";
        }

        if (hasMin)
        {
            PendingTaskState.Clear(session);
            return $"{inventoryFact}\n结论：{subject} 现存 {qty:0.##}，不低于阈值 {minStock:0.##}，暂不建议采购。";
        }

        return inventoryFact;
    }

    private static string TruncateForLog(string? s, int max) =>
        string.IsNullOrEmpty(s) ? string.Empty : s!.Length <= max ? s : s[..max] + "...";

    private static UserContext WithConfirmed(UserContext user, bool confirmed) =>
        new()
        {
            UserId = user.UserId,
            TenantId = user.TenantId,
            DisplayName = user.DisplayName,
            Roles = user.Roles,
            PermissionCodes = user.PermissionCodes,
            AccessToken = user.AccessToken,
            Channel = user.Channel,
            Confirmed = confirmed,
            TraceId = user.TraceId
        };

    private static string? JoinSummaries(List<string> summaries) =>
        summaries.Count == 0 ? null : string.Join(" | ", summaries);

    /// <summary>
    /// 库存自然语言 → 强制 call inventory.query。
    /// 仅库存意图；session 有 productId 不够（否则采购确认轮会被劫持再查一遍库存）。
    /// </summary>
    private static bool TryForceInventoryQuery(
        string message,
        AgentSession session,
        IReadOnlyList<AgentCapabilityDefinition> allowedCaps,
        out AgentPlanDecision decision)
    {
        decision = null!;
        if (!IsInventoryTaskIntent(session, message))
        {
            return false;
        }

        if (!allowedCaps.Any(t => string.Equals(t.Code, "inventory.query", StringComparison.OrdinalIgnoreCase)))
        {
            return false;
        }

        var args = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (session.Slots.TryGetValue("productId", out var pid) && !string.IsNullOrWhiteSpace(pid))
        {
            args["productId"] = pid.Trim();
        }

        if (session.Slots.TryGetValue("materialId", out var mid) && !string.IsNullOrWhiteSpace(mid))
        {
            args["materialId"] = mid.Trim();
        }

        if (session.Slots.TryGetValue("keywords", out var kw) && !string.IsNullOrWhiteSpace(kw))
        {
            args["keywords"] = kw.Trim();
        }
        else if (TryExtractInventoryKeywords(message, out var keywords))
        {
            args["keywords"] = keywords;
        }

        if (args.Count == 0)
        {
            return false;
        }

        // inventory.query 工作流至少需要 keywords 或 id
        if (!args.ContainsKey("keywords")
            && !args.ContainsKey("productId")
            && !args.ContainsKey("materialId"))
        {
            return false;
        }

        if (!args.ContainsKey("keywords") && session.Slots.TryGetValue("_resolved_product", out var rn))
        {
            args["keywords"] = rn;
        }

        decision = new AgentPlanDecision
        {
            Action = "call_tool",
            Tool = "inventory.query",
            Arguments = args,
            Reason = "deterministic_inventory_query"
        };
        return true;
    }

    private static bool IsPurchaseTaskIntent(AgentSession session, string? message)
    {
        // 正规路径：会话挂起了采购待办
        if (string.Equals(
                PendingTaskState.GetKind(session),
                PendingTaskState.KindPurchaseCreate,
                StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        if (session.Slots.TryGetValue("_task_intent", out var intent) && !string.IsNullOrWhiteSpace(intent))
        {
            if (string.Equals(intent, PendingTaskState.KindPurchaseCreate, StringComparison.OrdinalIgnoreCase)
                || (intent.Contains("purchase", StringComparison.OrdinalIgnoreCase)
                    && !string.Equals(intent, "inventory_purchase_check", StringComparison.OrdinalIgnoreCase)))
            {
                return true;
            }

            // 本轮 TaskPlan 仍是库存检查，但用户话是推进采购 → 仅当已有挂起或明确采购写入意图
            if (string.Equals(intent, "inventory_purchase_check", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
        }

        return false;
    }

    private static bool IsInventoryTaskIntent(AgentSession session, string? message)
    {
        if (IsPurchaseTaskIntent(session, message))
        {
            return false;
        }

        if (session.Slots.TryGetValue("_task_intent", out var intent) && !string.IsNullOrWhiteSpace(intent))
        {
            if (string.Equals(intent, "inventory_purchase_check", StringComparison.OrdinalIgnoreCase)
                || intent.Contains("inventory", StringComparison.OrdinalIgnoreCase)
                || intent.Contains("stock", StringComparison.OrdinalIgnoreCase)
                || intent.Contains("库存", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return LooksLikeInventoryCheck(message);
    }

    private static bool HasResolvedPurchaseTarget(AgentSession session) =>
        (session.Slots.TryGetValue("productId", out var p) && !string.IsNullOrWhiteSpace(p))
        || (session.Slots.TryGetValue("materialId", out var m) && !string.IsNullOrWhiteSpace(m));

    private static bool LooksLikeInventoryCheck(string? message)
    {
        var text = (message ?? string.Empty).Trim();
        return text.Contains("库存", StringComparison.Ordinal)
               || text.Contains("还有多少", StringComparison.Ordinal)
               || text.Contains("现存", StringComparison.Ordinal);
    }


    private static void ApplyTaskPlanToSession(AgentSession session, AgentTaskPlan plan)
    {
        session.Slots["_task_intent"] = plan.Intent;
        session.Slots["_task_reason"] = plan.Reason ?? string.Empty;
        if (plan.SuggestedSteps.Count > 0)
        {
            session.Slots["_task_steps"] = string.Join(",", plan.SuggestedSteps);
        }

        foreach (var (k, v) in plan.Entities)
        {
            if (!string.IsNullOrWhiteSpace(v))
            {
                session.Slots[$"_ent_{k}"] = v.Trim();
                // 常用实体提升到执行槽位
                if (string.Equals(k, "product", StringComparison.OrdinalIgnoreCase))
                {
                    session.Slots["keywords"] = v.Trim();
                }
                else if (string.Equals(k, "minStock", StringComparison.OrdinalIgnoreCase))
                {
                    session.Slots["minStock"] = v.Trim();
                }
                else if (string.Equals(k, "purchaseQuantity", StringComparison.OrdinalIgnoreCase))
                {
                    session.Slots["purchaseQuantity"] = v.Trim();
                }
            }
        }
    }

    private static void ApplyProductResolveToSession(AgentSession session, ProductResolveResult resolved)
    {
        if (!string.IsNullOrWhiteSpace(resolved.Name))
        {
            session.Slots["keywords"] = resolved.Name!;
            session.Slots["_resolved_product"] = resolved.Name!;
        }

        if (resolved.ProductId is > 0)
        {
            session.Slots["productId"] = resolved.ProductId.Value.ToString();
        }

        if (resolved.MaterialId is > 0)
        {
            session.Slots["materialId"] = resolved.MaterialId.Value.ToString();
        }

        if (resolved.BaseUomId is > 0)
        {
            session.Slots["uomId"] = resolved.BaseUomId.Value.ToString(CultureInfo.InvariantCulture);
        }

        if (!string.IsNullOrWhiteSpace(resolved.Sku))
        {
            session.Slots["sku"] = resolved.Sku!;
        }
    }

    private static bool TryExtractInventoryKeywords(string message, out string keywords)
    {
        keywords = string.Empty;
        var text = (message ?? string.Empty).Trim();
        if (text.Length == 0 || !text.Contains("库存", StringComparison.Ordinal))
        {
            return false;
        }

        var name = ProductNameNormalizer.Extract(text);
        if (string.IsNullOrWhiteSpace(name))
        {
            return false;
        }

        keywords = name;
        return true;
    }

    /// <summary>
    /// 清洗品名关键词：去掉「库存」后半段条件句，避免复合指令污染主档检索。
    /// </summary>
    private static string SanitizeProductKeywords(string raw)
    {
        var cleaned = ProductNameNormalizer.Clean(raw);
        if (!string.IsNullOrWhiteSpace(cleaned))
        {
            return cleaned;
        }

        return ProductNameNormalizer.Extract(raw) ?? string.Empty;
    }

    private static bool TryGetAuthTerminal(
        IReadOnlyList<AgentPlanObservation> observations,
        out string phase,
        out string fallback)
    {
        phase = "auth_failed";
        fallback = string.Empty;
        var authHit = observations.LastOrDefault(IsAuthFailure);
        if (authHit is null)
        {
            return false;
        }

        fallback =
            "下游接口鉴权失败（HTTP 401/403），未能查询到真实业务数据。"
            + "请在请求中携带有效 AccessToken，或配置 Agent:HostApi / AuthProfiles 凭证后重试。"
            + "本次不会返回任何库存/订单数字。";
        if (!string.IsNullOrWhiteSpace(authHit.Error))
        {
            fallback += $"（详情：{authHit.Error}）";
        }

        return true;
    }

    private static bool IsAuthFailure(AgentPlanObservation o) =>
        !o.Success
        && (string.Equals(o.ErrorKind, "auth", StringComparison.OrdinalIgnoreCase)
            || o.HttpStatusCode is 401 or 403
            || (o.Error?.Contains("HTTP 401", StringComparison.OrdinalIgnoreCase) ?? false)
            || (o.Error?.Contains("HTTP 403", StringComparison.OrdinalIgnoreCase) ?? false)
            || (o.Error?.Contains("鉴权", StringComparison.Ordinal) ?? false)
            || (o.Summary?.Contains("鉴权失败", StringComparison.Ordinal) ?? false)
            || (o.Summary?.Contains("HTTP 401", StringComparison.OrdinalIgnoreCase) ?? false));

    private static bool TryStopDeadLoop(
        IReadOnlyList<AgentPlanObservation> observations,
        AgentPlanDecision decision,
        out string phase,
        out string fallback)
    {
        phase = "tool_error";
        fallback = string.Empty;
        var tool = decision.Tool ?? string.Empty;

        // 同能力 + 同参已成功：事实已够，禁止再查（本次日志里刷了 6 轮 inventory.query）
        var sameArgsOk = observations.LastOrDefault(o =>
            o.Success
            && string.Equals(o.Tool, tool, StringComparison.OrdinalIgnoreCase)
            && SameArguments(o.Arguments, decision.Arguments));

        if (sameArgsOk is not null)
        {
            phase = "already_answered";
            fallback = string.IsNullOrWhiteSpace(sameArgsOk.Summary)
                ? $"已查询 `{tool}`，请基于已有结果回答用户。"
                : sameArgsOk.Summary;
            return true;
        }

        var authHit = observations.LastOrDefault(o =>
            string.Equals(o.Tool, tool, StringComparison.OrdinalIgnoreCase)
            && IsAuthFailure(o));

        if (authHit is not null)
        {
            phase = "auth_failed";
            fallback =
                "下游接口鉴权失败（HTTP 401/403），未能查询到真实业务数据。"
                + "请检查 AccessToken / 权限配置后重试，不要重复同一查询。";
            return true;
        }

        var sameArgsFail = observations.LastOrDefault(o =>
            !o.Success
            && string.Equals(o.Tool, tool, StringComparison.OrdinalIgnoreCase)
            && SameArguments(o.Arguments, decision.Arguments));

        if (sameArgsFail is not null)
        {
            phase = "retry_blocked";
            fallback =
                $"能力 `{tool}` 已用相同参数失败（{sameArgsFail.Error ?? sameArgsFail.Summary}）。请换参数、澄清需求或结束，禁止同参重试。";
            return true;
        }

        // Stub 假成功也禁止同参再刷（历史兜底；正常路径 4xx 已不再 stub）
        var stubHit = observations.LastOrDefault(o =>
            string.Equals(o.Tool, tool, StringComparison.OrdinalIgnoreCase)
            && SameArguments(o.Arguments, decision.Arguments)
            && (o.Summary.Contains("已回退 stub", StringComparison.OrdinalIgnoreCase)
                || string.Equals(o.ErrorKind, "stub", StringComparison.OrdinalIgnoreCase)));

        if (stubHit is not null)
        {
            phase = "stub_blocked";
            fallback =
                $"能力 `{tool}` 上次为 stub 回退结果，不能当作真实业务数据反复调用。请修复下游 API 或凭证后再查。";
            return true;
        }

        return false;
    }

    private static bool SameArguments(
        Dictionary<string, string>? a,
        Dictionary<string, string>? b)
    {
        a ??= new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        b ??= new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (a.Count != b.Count)
        {
            return false;
        }

        foreach (var (k, v) in a)
        {
            if (!b.TryGetValue(k, out var bv)
                || !string.Equals((v ?? "").Trim(), (bv ?? "").Trim(), StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
        }

        return true;
    }

    private static string? ClassifyError(string? error, int? httpStatus)
    {
        if (httpStatus is 401 or 403)
        {
            return "auth";
        }

        if (httpStatus is > 0)
        {
            return "http";
        }

        var err = error ?? string.Empty;
        if (err.Contains("HTTP 401", StringComparison.OrdinalIgnoreCase)
            || err.Contains("HTTP 403", StringComparison.OrdinalIgnoreCase)
            || err.Contains("鉴权", StringComparison.Ordinal))
        {
            return "auth";
        }

        return string.IsNullOrWhiteSpace(err) ? null : "error";
    }

    private static string ExtractPreview(object? data)
    {
        if (data is null)
        {
            return string.Empty;
        }

        try
        {
            var json = System.Text.Json.JsonSerializer.Serialize(data);
            return json.Length <= 1500 ? json : json[..1500] + "...";
        }
        catch
        {
            return data.ToString() ?? string.Empty;
        }
    }

    private static string BuildClarificationFallback(IntentResult intent) =>
        intent.MissingSlots.Count > 0
            ? $"还需要补充：{string.Join("、", intent.MissingSlots)}"
            : "请再具体一些，例如品名、SKU 或订单号。";

    /// <summary>Knowledge 车道：仅 RAG → Reply，不进 Planner / 业务 API。</summary>
    private async Task<(
        IntentResult Intent,
        string Phase,
        string? ToolSummary,
        string Fallback,
        string KnowledgeText)> RunKnowledgeLaneAsync(
        AgentSession session,
        AgentChatRequest request,
        UserContext user,
        System.Diagnostics.Activity? chatActivity,
        CancellationToken ct)
    {
        var knowledgeCfg = options.CurrentValue.Knowledge;
        IReadOnlyList<KnowledgeHit> knowledgeHits = [];
        var knowledgeText = "(无命中知识)";

        if (knowledgeCfg.Enabled)
        {
            knowledgeHits = await knowledgeRetriever.SearchAsync(
                request.Message, user, knowledgeCfg.TopK, ct);
            knowledgeText = KnowledgeHitFormatter.FormatForPrompt(knowledgeHits);
            chatActivity?.SetTag("agent.rag.auto_hits", knowledgeHits.Count);
        }

        logger.LogInformation(
            "Knowledge lane RAG hits={Hits} best={Best}",
            knowledgeHits.Count,
            knowledgeHits.Count == 0 ? "-" : knowledgeHits.Max(h => h.Score).ToString("0.##"));

        var hasHits = knowledgeHits.Count > 0
                      && !knowledgeText.Contains("(无命中知识)", StringComparison.Ordinal);

        return (
            new IntentResult
            {
                Intent = "knowledge.answer",
                Confidence = hasHits ? 0.92 : 0.6,
                ReplyHint = hasHits
                    ? "请严格依据【知识库片段】作答，勿编造、勿调用业务接口。"
                    : "知识库未命中相关片段，请如实说明，并建议用户换种问法或联系人工。"
            },
            hasHits ? "knowledge_ok" : "knowledge_miss",
            hasHits ? "Knowledge 车道：已 RAG，未调用业务 API。" : "Knowledge 车道：RAG 未命中。",
            hasHits
                ? "请根据知识库片段完整、严谨地回答；有分项则分项列出，勿笼统合并。"
                : "知识库暂无相关说明，请告知用户未检索到，不要编造政策。",
            knowledgeText);
    }
}
