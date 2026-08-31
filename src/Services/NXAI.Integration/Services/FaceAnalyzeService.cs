using NXAI.Integration.Application.Messages;
using NXAI.Integration.Application.Vendors;

namespace NXAI.Integration.Application.Services;

/// <summary>面诊编排：校验入参 → 按厂商族解析插件 → 委托 Handler。</summary>
public sealed class FaceAnalyzeService(
    FaceTongueVendorHandlerResolver handlerResolver,
    ILogger<FaceAnalyzeService> logger)
{
    public async Task<ModalityAnalyzeResult> AnalyzeFirstRoundAsync(
        DiagnosisAnalyzeRequested message,
        CancellationToken cancellationToken = default)
    {
        var snapshot = message.AlgorithmSnapshot;
        if (!VendorFamily.IsFaceHttp(snapshot.ProviderCode))
        {
            return ModalityAnalyzeResult.Fail(
                "UNSUPPORTED_PROVIDER",
                $"面诊暂不支持 providerCode={snapshot.ProviderCode}（需 *-Face 且已注册面舌厂商插件）");
        }

        if (!VendorCallContext.TryCreate(snapshot, out var call, out var ctxError))
        {
            return ModalityAnalyzeResult.Fail("INVALID_SNAPSHOT", ctxError);
        }

        if (string.IsNullOrWhiteSpace(message.Images?.Front))
        {
            return ModalityAnalyzeResult.Fail("INVALID_IMAGES", "面诊 front 不能为空");
        }

        if (!handlerResolver.TryResolve(call.Family, out var handler))
        {
            return ModalityAnalyzeResult.Fail(
                "UNSUPPORTED_PROVIDER",
                $"未注册厂商插件 family={call.Family}，已注册: {string.Join(',', handlerResolver.RegisteredFamilies)}");
        }

        try
        {
            return await handler.AnalyzeFaceFirstRoundAsync(call, message, cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Face first round failed SessionId={SessionId}", message.SessionId);
            return ModalityAnalyzeResult.Fail("VENDOR_ERROR", ex.Message);
        }
    }

    public async Task<ModalityAnalyzeResult> SubmitAnswersAsync(
        DiagnosisFaceAnswerRequested message,
        CancellationToken cancellationToken = default)
    {
        var snapshot = message.AlgorithmSnapshot;
        if (!VendorFamily.IsFaceHttp(snapshot.ProviderCode))
        {
            return ModalityAnalyzeResult.Fail(
                "UNSUPPORTED_PROVIDER",
                $"面诊暂不支持 providerCode={snapshot.ProviderCode}（需 *-Face 且已注册面舌厂商插件）");
        }

        if (!VendorCallContext.TryCreate(snapshot, out var call, out var ctxError))
        {
            return ModalityAnalyzeResult.Fail("INVALID_SNAPSHOT", ctxError);
        }

        if (string.IsNullOrWhiteSpace(message.VendorSessionRef))
        {
            return ModalityAnalyzeResult.Fail("INVALID_SESSION", "vendorSessionRef 不能为空");
        }

        if (message.Answers.Count == 0)
        {
            return ModalityAnalyzeResult.Fail("INVALID_ANSWERS", "answers 不能为空");
        }

        if (!handlerResolver.TryResolve(call.Family, out var handler))
        {
            return ModalityAnalyzeResult.Fail(
                "UNSUPPORTED_PROVIDER",
                $"未注册厂商插件 family={call.Family}，已注册: {string.Join(',', handlerResolver.RegisteredFamilies)}");
        }

        try
        {
            return await handler.SubmitFaceAnswersAsync(call, message, cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Face answer failed SessionId={SessionId}", message.SessionId);
            return ModalityAnalyzeResult.Fail("VENDOR_ERROR", ex.Message);
        }
    }
}
