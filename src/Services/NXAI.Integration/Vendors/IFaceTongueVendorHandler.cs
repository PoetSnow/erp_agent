using NXAI.Integration.Application.Messages;
using NXAI.Integration.Application.Services;

namespace NXAI.Integration.Application.Vendors;

/// <summary>
/// 面/舌 HTTP 厂商插件。同族一套签名；新增厂商：实现本接口并 DI 注册，无需改 AnalyzeService 分支。
/// </summary>
public interface IFaceTongueVendorHandler
{
    /// <summary>厂商族前缀，如 XA / AL。</summary>
    string Family { get; }

    Task<ModalityAnalyzeResult> AnalyzeTongueAsync(
        VendorCallContext call,
        DiagnosisAnalyzeRequested message,
        CancellationToken cancellationToken = default);

    Task<ModalityAnalyzeResult> AnalyzeFaceFirstRoundAsync(
        VendorCallContext call,
        DiagnosisAnalyzeRequested message,
        CancellationToken cancellationToken = default);

    Task<ModalityAnalyzeResult> SubmitFaceAnswersAsync(
        VendorCallContext call,
        DiagnosisFaceAnswerRequested message,
        CancellationToken cancellationToken = default);
}
