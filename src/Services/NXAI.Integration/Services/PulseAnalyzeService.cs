using System.Text.Json;
using NXAI.Integration.Application.Messages;
using NXAI.Integration.Application.Models;
using NXAI.Integration.Application.Vendors;
using NXAI.Integration.Application.Vendors.Config;
using NXAI.Integration.Application.Vendors.Ppg;

namespace NXAI.Integration.Application.Services;

/// <summary>
/// 脉诊解读：本地 libppg（Provider 族 PF，如 PF-Pulse）。Endpoint/凭证不参与调用。
/// </summary>
public sealed class PulseAnalyzeService(
    PPGWrapper ppgWrapper,
    ILogger<PulseAnalyzeService> logger)
{
    public Task<ModalityAnalyzeResult> AnalyzeAsync(
        DiagnosisAnalyzeRequested message,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(message.PulsePayload))
        {
            return Task.FromResult(ModalityAnalyzeResult.Fail("INVALID_PAYLOAD", "pulsePayload 不能为空"));
        }

        var providerCode = message.AlgorithmSnapshot.ProviderCode;
        if (!VendorFamily.IsPfPulse(providerCode))
        {
            return Task.FromResult(ModalityAnalyzeResult.Fail(
                "UNSUPPORTED_PROVIDER",
                $"脉诊暂不支持 providerCode={providerCode}，请配置 PF-Pulse"));
        }

        // 预留：ConfigJson 可带 nativeDirectory；本期 libppg 仍用进程默认目录。
        _ = VendorConfigParser.ParsePf(message.AlgorithmSnapshot.ConfigJson);

        try
        {
            using var doc = JsonDocument.Parse(message.PulsePayload);
            var root = doc.RootElement.Clone();
            return Task.FromResult(AnalyzeWithPpgLocal(message, root));
        }
        catch (JsonException ex)
        {
            logger.LogWarning(ex, "Invalid pulse payload SessionId={SessionId}", message.SessionId);
            return Task.FromResult(ModalityAnalyzeResult.Fail("INVALID_PAYLOAD", "pulsePayload 不是合法 JSON"));
        }
    }

    private ModalityAnalyzeResult AnalyzeWithPpgLocal(DiagnosisAnalyzeRequested message, JsonElement root)
    {
        try
        {
            var input = PpgInputAssembler.FromJsonElement(root);
            var ret = ppgWrapper.PPGMaiXiangJianCe(input.Samples, input.RowLen, input.ColLen, out var output);
            if (ret != 0)
            {
                logger.LogWarning(
                    "PPG analyze failed SessionId={SessionId} ret={Ret}",
                    message.SessionId, ret);
                return ModalityAnalyzeResult.Fail("PPG_ANALYZE_FAILED", $"libppg 返回错误码 {ret}");
            }

            var rules = PpgResultParser.Parse(output.s_res, output.maixiang_res);
            var unified = PpgPulseUnifiedMapper.Map(output, rules, message.SessionId);
            return ModalityAnalyzeResult.Completed(unified, unified.Meta.LogId);
        }
        catch (InvalidOperationException ex)
        {
            logger.LogWarning(ex, "PPG input invalid SessionId={SessionId}", message.SessionId);
            return ModalityAnalyzeResult.Fail("INVALID_PAYLOAD", ex.Message);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "PPG analyze error SessionId={SessionId}", message.SessionId);
            return ModalityAnalyzeResult.Fail("PPG_ANALYZE_FAILED", ex.Message);
        }
    }
}
