using NXAI.Integration.Application.Adapters;
using NXAI.Integration.Application.Face;
using NXAI.Integration.Application.Messages;
using NXAI.Integration.Application.Models;
using NXAI.Integration.Application.Services;
using NXAI.Integration.Application.Vendors.Config;
using NXAI.Integration.Application.Vendors.Al.Macrocura;

namespace NXAI.Integration.Application.Vendors.Al;

/// <summary>AL 面舌插件（网关 HTTP → Unified）。</summary>
public sealed class AlFaceTongueVendorHandler(
    IAlVendorClient alClient,
    DiagnosisNormalizationService normalization) : IFaceTongueVendorHandler
{
    public string Family => VendorFamily.Al;

    public async Task<ModalityAnalyzeResult> AnalyzeTongueAsync(
        VendorCallContext call,
        DiagnosisAnalyzeRequested message,
        CancellationToken cancellationToken = default)
    {
        var front = message.Images?.Front;
        var config = VendorConfigParser.ParseAl(call.ConfigJson);
        var apiResult = await alClient.DiagnoseAsync(
            call.Endpoint,
            config,
            new FaceTongueDetectRequest
            {
                Scene = 2,
                TfImage = front,
                TbImage = message.Images?.Bottom,
                Gender = message.Gender
            },
            cancellationToken);

        if (apiResult.Parsed is null)
        {
            return ModalityAnalyzeResult.Fail("VENDOR_PARSE_ERROR", $"厂商响应无法解析: {apiResult.RawBody}");
        }

        var unified = normalization.NormalizeAlgorithmJson(
            apiResult.Parsed.Value, DiagnosisModality.Tongue, "A", includeRaw: false);
        FaceTongueAnalyzeMeta.Apply(unified, message, front, message.Images?.Bottom);
        return ModalityAnalyzeResult.Completed(unified, unified.Meta.LogId);
    }

    public async Task<ModalityAnalyzeResult> AnalyzeFaceFirstRoundAsync(
        VendorCallContext call,
        DiagnosisAnalyzeRequested message,
        CancellationToken cancellationToken = default)
    {
        var front = message.Images?.Front;
        var config = VendorConfigParser.ParseAl(call.ConfigJson);
        var apiResult = await alClient.DiagnoseAsync(
            call.Endpoint,
            config,
            new FaceTongueDetectRequest
            {
                Scene = 1,
                FfImage = front,
                Gender = message.Gender
            },
            cancellationToken);

        if (apiResult.Parsed is null)
        {
            return ModalityAnalyzeResult.Fail("VENDOR_PARSE_ERROR", $"厂商响应无法解析: {apiResult.RawBody}");
        }

        var root = apiResult.Parsed.Value;
        if (DiagnosisQuestionParser.IsAlgorithmAFinalReport(root))
        {
            var unified = normalization.NormalizeAlgorithmJson(root, DiagnosisModality.Face, "A", includeRaw: false);
            FaceTongueAnalyzeMeta.Apply(unified, message, front);
            unified.Meta.Images!.Front = front;
            return ModalityAnalyzeResult.Completed(unified, unified.Meta.LogId);
        }

        if (!DiagnosisQuestionParser.TryParseAlgorithmAQuestions(root, out var sessionId, out var questions))
        {
            return ModalityAnalyzeResult.Fail("VENDOR_INVALID", "面诊首轮未返回题目且非终态报告");
        }

        var logId = root.TryGetProperty("log_id", out var l) ? l.GetString() : null;
        return ModalityAnalyzeResult.AwaitingQuestions(questions, sessionId, logId);
    }

    public async Task<ModalityAnalyzeResult> SubmitFaceAnswersAsync(
        VendorCallContext call,
        DiagnosisFaceAnswerRequested message,
        CancellationToken cancellationToken = default)
    {
        var config = VendorConfigParser.ParseAl(call.ConfigJson);
        var reportRequest = new FaceTongueReportRequest
        {
            SessionId = message.VendorSessionRef,
            Answers = message.Answers
                .Where(a => !string.IsNullOrWhiteSpace(a.SubjectTitle) || !string.IsNullOrWhiteSpace(a.AnswerCode))
                .Select(a => new FaceTongueReportAnswer
                {
                    Name = a.SubjectTitle ?? a.SubjectId,
                    Value = a.AnswerCode ?? a.AnswerText
                })
                .ToList()
        };

        var apiResult = await alClient.GetReportAsync(
            call.Endpoint,
            config,
            reportRequest,
            cancellationToken);

        if (apiResult.Parsed is null)
        {
            return ModalityAnalyzeResult.Fail("VENDOR_PARSE_ERROR", $"报告响应无法解析: {apiResult.RawBody}");
        }

        var unified = normalization.NormalizeAlgorithmJson(
            apiResult.Parsed.Value, DiagnosisModality.Face, "A", includeRaw: false);
        unified.Meta.RecordId = message.SessionId.ToString();
        return ModalityAnalyzeResult.Completed(unified, unified.Meta.LogId);
    }
}
