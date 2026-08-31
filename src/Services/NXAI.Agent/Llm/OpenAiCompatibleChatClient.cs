using System.Diagnostics;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using NXAI.Agent.Application.Telemetry;

namespace NXAI.Agent.Application.Llm;

/// <summary>
/// Sprint 2：OpenAI 兼容端点的 <see cref="IChatClient"/> 实现（支持运行时 Profile 热切换）。
/// </summary>
public sealed class OpenAiCompatibleChatClient(
    HttpClient http,
    IAgentLlmRuntime runtime,
    IAgentTurnTelemetry turnTelemetry,
    ILogger<OpenAiCompatibleChatClient> logger) : IChatClient
{
    public const string HttpClientName = "agent-llm";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages,
        ChatOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var callId = Guid.NewGuid().ToString("N")[..12];
        var conn = runtime.GetActive();
        if (!conn.IsReady)
        {
            logger.LogError(
                "LLM[{CallId}] skip: profile={Profile} endpoint/model not ready",
                callId, conn.ProfileCode);
            throw new InvalidOperationException("Agent LLM endpoint/model is not configured");
        }

        var messageList = messages.ToList();
        var forceJson = IsJsonResponse(options) || LooksLikeJsonRequest(messageList);
        var useJsonFormat = forceJson && (options?.ResponseFormat is ChatResponseFormatJson || conn.UseJsonResponseFormat);
        // 若 ChatOptions 显式要求 JSON，本地模型不支持 response_format 时仍尽量请求
        if (options?.ResponseFormat is ChatResponseFormatJson && conn.UseJsonResponseFormat)
        {
            useJsonFormat = true;
        }

        var mode = forceJson ? "json" : "text";
        var temperature = options?.Temperature is float t
            ? t
            : forceJson
                ? conn.Temperature
                : Math.Clamp(conn.Temperature + 0.3f, 0.2f, 0.9f);

        var model = !string.IsNullOrWhiteSpace(options?.ModelId) ? options!.ModelId! : conn.ModelName;
        var url = BuildUrl(conn);

        using var llmActivity = AgentTelemetry.StartLlm(conn.ProfileCode, model, mode);
        llmActivity?.SetTag("agent.llm.call_id", callId);
        llmActivity?.SetTag("gen_ai.system", "openai_compatible");
        llmActivity?.SetTag("gen_ai.request.model", model);

        logger.LogInformation(
            "LLM[{CallId}] IChatClient start mode={Mode} profile={Profile} provider={Provider} model={Model} url={Url} temp={Temp} jsonFormat={JsonFormat} msgs={MsgCount}",
            callId, mode, conn.ProfileCode, conn.ProviderCode, model, url, temperature, useJsonFormat, messageList.Count);

        var apiMessages = messageList.Select(m => new
        {
            role = ToOpenAiRole(m.Role),
            content = m.Text ?? string.Empty
        }).ToArray();

        object body = useJsonFormat
            ? new
            {
                model,
                temperature,
                response_format = new { type = "json_object" },
                messages = apiMessages
            }
            : new
            {
                model,
                temperature,
                messages = apiMessages
            };

        using var req = new HttpRequestMessage(HttpMethod.Post, url);
        if (!string.IsNullOrWhiteSpace(conn.ApiKey))
        {
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", conn.ApiKey);
        }

        req.Content = new StringContent(JsonSerializer.Serialize(body, JsonOptions), Encoding.UTF8, "application/json");

        var sw = Stopwatch.StartNew();
        try
        {
            using var resp = await http.SendAsync(req, cancellationToken);
            var raw = await resp.Content.ReadAsStringAsync(cancellationToken);
            sw.Stop();
            llmActivity?.SetTag("agent.llm.elapsed_ms", sw.ElapsedMilliseconds);
            llmActivity?.SetTag("http.response.status_code", (int)resp.StatusCode);

            if (!resp.IsSuccessStatusCode)
            {
                logger.LogWarning(
                    "LLM[{CallId}] http failed status={Status} elapsedMs={Elapsed} body={Body}",
                    callId, (int)resp.StatusCode, sw.ElapsedMilliseconds, Truncate(raw, 800));
                AgentTelemetry.SetOk(llmActivity, false);
                throw new InvalidOperationException($"LLM call failed: {(int)resp.StatusCode}");
            }

            string? content;
            int promptTokens = 0, completionTokens = 0, totalTokens = 0;
            try
            {
                using var doc = JsonDocument.Parse(raw);
                content = doc.RootElement
                    .GetProperty("choices")[0]
                    .GetProperty("message")
                    .GetProperty("content")
                    .GetString();

                if (doc.RootElement.TryGetProperty("usage", out var usage))
                {
                    logger.LogInformation("LLM[{CallId}] usage {Usage}", callId, Truncate(usage.ToString(), 300));
                    if (usage.TryGetProperty("prompt_tokens", out var pt))
                    {
                        promptTokens = pt.GetInt32();
                    }

                    if (usage.TryGetProperty("completion_tokens", out var ctTok))
                    {
                        completionTokens = ctTok.GetInt32();
                    }

                    if (usage.TryGetProperty("total_tokens", out var tt))
                    {
                        totalTokens = tt.GetInt32();
                    }
                    else
                    {
                        totalTokens = promptTokens + completionTokens;
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "LLM[{CallId}] parse failed raw={Raw}", callId, Truncate(raw, 800));
                throw new InvalidOperationException("LLM response parse failed", ex);
            }

            if (string.IsNullOrWhiteSpace(content))
            {
                throw new InvalidOperationException("LLM returned empty content");
            }

            var trimmed = content.Trim();
            logger.LogInformation(
                "LLM[{CallId}] ok mode={Mode} elapsedMs={Elapsed} contentLen={Len} preview={Preview}",
                callId, mode, sw.ElapsedMilliseconds, trimmed.Length, Truncate(trimmed, 400));
            AgentTelemetry.SetOk(llmActivity, true);

            turnTelemetry.AddLlmCall(new AgentLlmCallUsage
            {
                CallId = callId,
                Profile = conn.ProfileCode,
                Model = model,
                PromptTokens = promptTokens,
                CompletionTokens = completionTokens,
                TotalTokens = totalTokens,
                ElapsedMs = sw.ElapsedMilliseconds
            });

            return new ChatResponse(new ChatMessage(ChatRole.Assistant, trimmed))
            {
                ModelId = model,
                AdditionalProperties = new AdditionalPropertiesDictionary
                {
                    ["call_id"] = callId,
                    ["elapsed_ms"] = sw.ElapsedMilliseconds,
                    ["profile"] = conn.ProfileCode,
                    ["prompt_tokens"] = promptTokens,
                    ["completion_tokens"] = completionTokens,
                    ["total_tokens"] = totalTokens
                }
            };
        }
        catch (Exception ex)
        {
            AgentTelemetry.SetError(llmActivity, ex);
            throw;
        }
    }

    public async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages,
        ChatOptions? options = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        // 本地/兼容网关多数未开 stream；先非流式再一次推送，保证接口完备。
        var response = await GetResponseAsync(messages, options, cancellationToken);
        yield return new ChatResponseUpdate(ChatRole.Assistant, response.Text);
    }

    public object? GetService(Type serviceType, object? serviceKey = null)
    {
        if (serviceType == typeof(IChatClient) || serviceType == typeof(OpenAiCompatibleChatClient))
        {
            return this;
        }

        if (serviceType == typeof(IAgentLlmRuntime))
        {
            return runtime;
        }

        return null;
    }

    public void Dispose()
    {
        // HttpClient 由 IHttpClientFactory 管理
    }

    private static bool IsJsonResponse(ChatOptions? options) =>
        options?.ResponseFormat is ChatResponseFormatJson
        || string.Equals(options?.AdditionalProperties?.GetValueOrDefault("agent.force_json")?.ToString(), "true",
            StringComparison.OrdinalIgnoreCase);

    private static bool LooksLikeJsonRequest(IReadOnlyList<ChatMessage> messages)
    {
        var system = messages.FirstOrDefault(m => m.Role == ChatRole.System)?.Text ?? string.Empty;
        return system.Contains("只输出一个 JSON", StringComparison.Ordinal)
               || system.Contains("ONLY valid JSON", StringComparison.OrdinalIgnoreCase)
               || system.Contains("JSON 对象", StringComparison.Ordinal);
    }

    private static string ToOpenAiRole(ChatRole role)
    {
        if (role == ChatRole.System) return "system";
        if (role == ChatRole.Assistant) return "assistant";
        if (role == ChatRole.Tool) return "tool";
        return "user";
    }

    private static string BuildUrl(AgentLlmConnection conn)
    {
        var path = conn.ChatCompletionsPath.StartsWith('/')
            ? conn.ChatCompletionsPath
            : "/" + conn.ChatCompletionsPath;
        return conn.Endpoint.TrimEnd('/') + path;
    }

    private static string Truncate(string? s, int max)
    {
        if (string.IsNullOrEmpty(s))
        {
            return string.Empty;
        }

        return s.Length <= max ? s : s[..max] + "...";
    }
}
