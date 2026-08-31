using NXAI.Integration.Application.Messages;
using NXAI.Integration.Application.Models;
using NXAI.Integration.Application.Vendors;

namespace NXAI.Integration.Application.Services;

/// <summary>舌诊编排：校验入参 → 按厂商族解析插件 → 委托 Handler。</summary>
public sealed class TongueAnalyzeService(
    FaceTongueVendorHandlerResolver handlerResolver,
    ILogger<TongueAnalyzeService> logger)
{
    public async Task<ModalityAnalyzeResult> AnalyzeAsync(
        DiagnosisAnalyzeRequested message,
        CancellationToken cancellationToken = default)
    {
        var snapshot = message.AlgorithmSnapshot;
        if (!VendorFamily.IsTongueHttp(snapshot.ProviderCode))
        {
            return ModalityAnalyzeResult.Fail(
                "UNSUPPORTED_PROVIDER",
                $"舌诊暂不支持 providerCode={snapshot.ProviderCode}（需 *-Tongue 且已注册面舌厂商插件）");
        }

        if (!VendorCallContext.TryCreate(snapshot, out var call, out var ctxError))
        {
            return ModalityAnalyzeResult.Fail("INVALID_SNAPSHOT", ctxError);
        }

        if (string.IsNullOrWhiteSpace(message.Images?.Front))
        {
            return ModalityAnalyzeResult.Fail("INVALID_IMAGES", "舌面图 front 不能为空");
        }

        if (!handlerResolver.TryResolve(call.Family, out var handler))
        {
            return ModalityAnalyzeResult.Fail(
                "UNSUPPORTED_PROVIDER",
                $"未注册厂商插件 family={call.Family}，已注册: {string.Join(',', handlerResolver.RegisteredFamilies)}");
        }

        try
        {
            return await handler.AnalyzeTongueAsync(call, message, cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Tongue analyze failed SessionId={SessionId}", message.SessionId);
            return ModalityAnalyzeResult.Fail("VENDOR_ERROR", ex.Message);
        }
    }

    /// <summary>兼容旧调用；请改用 <see cref="FaceTongueAnalyzeMeta"/>。</summary>
    internal static void ApplyMeta(
        UnifiedHealthResponse unified,
        DiagnosisAnalyzeRequested message,
        string? front,
        string? bottom) =>
        FaceTongueAnalyzeMeta.Apply(unified, message, front, bottom);
}
