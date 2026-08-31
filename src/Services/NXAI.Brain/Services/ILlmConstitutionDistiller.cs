namespace NXAI.Brain.Application.Services;

using System.Text;
using System.Text.Json;
using NXAI.Brain.Application.Contracts;

/// <summary>LLM 从脉象推导体质（后续接入真实 LLM HTTP）。</summary>
public interface ILlmConstitutionDistiller
{
    Task<string?> DistillConstitutionAsync(
        RegulationSnapshotPayloadDto snapshot,
        DiagnosisFactBagDto facts,
        CancellationToken cancellationToken = default);
}

/// <summary>
/// 占位实现：已消费快照中的 LlmPrompt（营业域差异化），尚未调用真实模型。
/// 有提示词时用模板拼装；无提示词时回退为 derived_from_{pulse}。
/// </summary>
internal sealed class NullLlmConstitutionDistiller(
    ILogger<NullLlmConstitutionDistiller> logger) : ILlmConstitutionDistiller
{
    public Task<string?> DistillConstitutionAsync(
        RegulationSnapshotPayloadDto snapshot,
        DiagnosisFactBagDto facts,
        CancellationToken cancellationToken = default)
    {
        var first = facts.PulsePatterns.FirstOrDefault()?.Code;
        var prompt = snapshot.LlmPrompt;
        if (prompt is null
            || string.IsNullOrWhiteSpace(prompt.SystemPrompt)
            || string.IsNullOrWhiteSpace(prompt.UserPromptTemplate))
        {
            logger.LogDebug(
                "LLM distill without snapshot prompt SnapshotId={SnapshotId}; fallback stub",
                snapshot.SnapshotId);
            return Task.FromResult<string?>(first is null ? null : $"derived_from_{first}");
        }

        var pulseText = first ?? string.Empty;
        var factsJson = JsonSerializer.Serialize(facts.Fields);
        var user = prompt.UserPromptTemplate
            .Replace("{{pulse}}", pulseText, StringComparison.OrdinalIgnoreCase)
            .Replace("{{facts}}", factsJson, StringComparison.OrdinalIgnoreCase);

        logger.LogInformation(
            "LLM distill using snapshot prompt Code={Code} Domain={Domain} Source={Source} SnapshotId={SnapshotId} SystemLen={SystemLen} UserLen={UserLen}",
            prompt.Code,
            prompt.BusinessDomain,
            prompt.Source,
            snapshot.SnapshotId,
            prompt.SystemPrompt.Length,
            user.Length);

        // 真实 HTTP 接入前：仍返回可匹配的派生标签；提示词已就绪供后续客户端使用。
        _ = new StringBuilder()
            .AppendLine(prompt.SystemPrompt)
            .AppendLine(user);

        return Task.FromResult<string?>(first is null ? null : $"derived_from_{first}");
    }
}
