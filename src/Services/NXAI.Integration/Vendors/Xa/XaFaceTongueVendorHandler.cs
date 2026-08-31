using NXAI.Integration.Application.Messages;
using NXAI.Integration.Application.Services;
using NXAI.Integration.Application.Vendors.Config;

namespace NXAI.Integration.Application.Vendors.Xa;

/// <summary>寻艾面舌插件（协议待文档；配置从快照读取）。</summary>
public sealed class XaFaceTongueVendorHandler(IXaVendorClient xaClient) : IFaceTongueVendorHandler
{
    public string Family => VendorFamily.Xa;

    public async Task<ModalityAnalyzeResult> AnalyzeTongueAsync(
        VendorCallContext call,
        DiagnosisAnalyzeRequested message,
        CancellationToken cancellationToken = default)
    {
        var config = VendorConfigParser.ParseXa(call.ConfigJson);
        var result = await xaClient.DiagnoseAsync(
            call.Endpoint,
            config,
            new XaFaceTongueRequest
            {
                Scene = 2,
                FrontImage = message.Images?.Front,
                BottomImage = message.Images?.Bottom,
                Gender = message.Gender
            },
            cancellationToken);

        return MapDiagnoseResult(result, "寻艾舌诊返回未识别结果");
    }

    public async Task<ModalityAnalyzeResult> AnalyzeFaceFirstRoundAsync(
        VendorCallContext call,
        DiagnosisAnalyzeRequested message,
        CancellationToken cancellationToken = default)
    {
        var config = VendorConfigParser.ParseXa(call.ConfigJson);
        var result = await xaClient.DiagnoseAsync(
            call.Endpoint,
            config,
            new XaFaceTongueRequest
            {
                Scene = 1,
                FrontImage = message.Images?.Front,
                Gender = message.Gender
            },
            cancellationToken);

        return MapDiagnoseResult(result, "寻艾面诊返回未识别结果");
    }

    public async Task<ModalityAnalyzeResult> SubmitFaceAnswersAsync(
        VendorCallContext call,
        DiagnosisFaceAnswerRequested message,
        CancellationToken cancellationToken = default)
    {
        var config = VendorConfigParser.ParseXa(call.ConfigJson);
        var result = await xaClient.GetReportAsync(
            call.Endpoint,
            config,
            new XaFaceTongueReportRequest
            {
                SessionId = message.VendorSessionRef,
                Answers = message.Answers
                    .Where(a => !string.IsNullOrWhiteSpace(a.SubjectTitle) || !string.IsNullOrWhiteSpace(a.AnswerCode))
                    .Select(a => new XaFaceTongueReportAnswer
                    {
                        Name = a.SubjectTitle ?? a.SubjectId,
                        Value = a.AnswerCode ?? a.AnswerText
                    })
                    .ToList()
            },
            cancellationToken);

        return MapDiagnoseResult(result, "寻艾面诊报告返回未识别结果");
    }

    private static ModalityAnalyzeResult MapDiagnoseResult(XaApiResult result, string unrecognizedMessage)
    {
        if (result.IsImplementationPending)
        {
            return ModalityAnalyzeResult.Fail(XaApiResult.PendingCode, result.Message);
        }

        return ModalityAnalyzeResult.Fail("VENDOR_INVALID", unrecognizedMessage);
    }
}
