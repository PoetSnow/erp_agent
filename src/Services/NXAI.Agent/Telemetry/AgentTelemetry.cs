using System.Diagnostics;

namespace NXAI.Agent.Application.Telemetry;

/// <summary>
/// Agent Trace：BCL ActivitySource，由 Host 的 OpenTelemetry 订阅导出。
/// Sprint 1：一次 chat 请求可见 Retrieve → Plan → LLM → Authorize → Execute → Integration。
/// </summary>
public static class AgentTelemetry
{
    public const string ServiceName = "nxai-agent";
    public const string ActivitySourceName = "NXAI.Agent";

    public static readonly ActivitySource Source = new(ActivitySourceName, "1.0.0");

    public static class Tags
    {
        public const string TraceId = "agent.trace_id";
        public const string SessionId = "agent.session_id";
        public const string UserId = "agent.user_id";
        public const string TenantId = "agent.tenant_id";
        public const string Phase = "agent.phase";
        public const string State = "agent.state";
        public const string Step = "agent.step";
        public const string Capability = "agent.capability";
        public const string Tool = "agent.tool";
        public const string Intent = "agent.intent";
        public const string Action = "agent.action";
        public const string PermissionDenied = "agent.permission_denied";
        public const string ApprovalRequired = "agent.approval_required";
        public const string LlmProfile = "agent.llm.profile";
        public const string LlmModel = "agent.llm.model";
        public const string LlmMode = "agent.llm.mode";
        public const string RetrieveHitCount = "agent.retrieve.hit_count";
        public const string RetrieveCandidateCount = "agent.retrieve.candidate_count";
        public const string IntegrationAdapter = "agent.integration.adapter";
        public const string IntegrationMethod = "agent.integration.method";
        public const string IntegrationPath = "agent.integration.path";
        public const string IntegrationStatus = "agent.integration.status";
    }

    public static Activity? StartChat(string traceId, string? sessionId, string? userId, string? tenantId)
    {
        var activity = Source.StartActivity("agent.chat", ActivityKind.Server);
        if (activity is null)
        {
            return null;
        }

        activity.SetTag(Tags.TraceId, traceId);
        SetIfPresent(activity, Tags.SessionId, sessionId);
        SetIfPresent(activity, Tags.UserId, userId);
        SetIfPresent(activity, Tags.TenantId, tenantId);
        return activity;
    }

    public static Activity? StartState(string stateName, int? step = null)
    {
        var activity = Source.StartActivity($"agent.{stateName}", ActivityKind.Internal);
        activity?.SetTag(Tags.State, stateName);
        if (step.HasValue)
        {
            activity?.SetTag(Tags.Step, step.Value);
        }

        return activity;
    }

    public static Activity? StartLlm(string profile, string model, string mode)
    {
        var activity = Source.StartActivity("agent.llm", ActivityKind.Client);
        if (activity is null)
        {
            return null;
        }

        activity.SetTag(Tags.LlmProfile, profile);
        activity.SetTag(Tags.LlmModel, model);
        activity.SetTag(Tags.LlmMode, mode);
        return activity;
    }

    public static Activity? StartIntegration(string adapter, string method, string path)
    {
        var activity = Source.StartActivity("agent.integration", ActivityKind.Client);
        if (activity is null)
        {
            return null;
        }

        activity.SetTag(Tags.IntegrationAdapter, adapter);
        activity.SetTag(Tags.IntegrationMethod, method);
        activity.SetTag(Tags.IntegrationPath, TruncatePath(path));
        return activity;
    }

    public static void SetOk(Activity? activity, bool ok)
    {
        if (activity is null)
        {
            return;
        }

        activity.SetStatus(ok ? ActivityStatusCode.Ok : ActivityStatusCode.Error);
    }

    public static void SetError(Activity? activity, Exception ex)
    {
        if (activity is null)
        {
            return;
        }

        activity.SetStatus(ActivityStatusCode.Error, ex.Message);
        activity.SetTag("exception.type", ex.GetType().FullName);
        activity.SetTag("exception.message", ex.Message);
    }

    private static void SetIfPresent(Activity activity, string key, string? value)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            activity.SetTag(key, value);
        }
    }

    private static string TruncatePath(string path)
    {
        if (string.IsNullOrEmpty(path))
        {
            return string.Empty;
        }

        var q = path.IndexOf('?', StringComparison.Ordinal);
        return q < 0 ? path : path[..q];
    }
}
