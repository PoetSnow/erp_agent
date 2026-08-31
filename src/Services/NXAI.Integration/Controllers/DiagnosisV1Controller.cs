using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NXAI.Integration.Application.Cap;
using NXAI.Integration.Application.Contracts;
using NXAI.Integration.Application.Services;
using NXAI.Integration.Application.Messages;

namespace NXAI.AI.Integration.Controllers;

/// <summary>
/// HTTP 同步推理 API（舌/面/脉），与 CAP 共用同一套分析服务。
/// </summary>
[ApiController]
[Route("v1")]
public sealed class DiagnosisV1Controller(
    DiagnosisAnalyzeRequestedHandler analyzeHandler,
    FaceAnalyzeService faceAnalyzeService) : ControllerBase
{
    [HttpPost("tongue/analyze")]
    [ProducesResponseType(typeof(DiagnosisAnalyzeHttpResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<DiagnosisAnalyzeHttpResponse>> TongueAnalyzeAsync(
        [FromBody] DiagnosisAnalyzeRequested input,
        CancellationToken cancellationToken)
    {
        EnsureRequest(input);
        input.Modality = "tongue";
        var result = await analyzeHandler.AnalyzeAsync(input, cancellationToken);
        return Ok(ToHttpResponse(input, result));
    }

    [HttpPost("face/analyze")]
    [ProducesResponseType(typeof(DiagnosisAnalyzeHttpResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<DiagnosisAnalyzeHttpResponse>> FaceAnalyzeAsync(
        [FromBody] DiagnosisAnalyzeRequested input,
        CancellationToken cancellationToken)
    {
        EnsureRequest(input);
        input.Modality = "face";
        var result = await analyzeHandler.AnalyzeAsync(input, cancellationToken);
        return Ok(ToHttpResponse(input, result));
    }

    [HttpPost("face/answer")]
    [ProducesResponseType(typeof(DiagnosisAnalyzeHttpResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<DiagnosisAnalyzeHttpResponse>> FaceAnswerAsync(
        [FromBody] DiagnosisFaceAnswerRequested input,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(input.RequestId))
        {
            input.RequestId = Guid.NewGuid().ToString("N");
        }

        var result = await faceAnalyzeService.SubmitAnswersAsync(input, cancellationToken);
        return Ok(new DiagnosisAnalyzeHttpResponse
        {
            RequestId = input.RequestId,
            SessionId = input.SessionId,
            Status = result.Success ? result.Status : "failed",
            Unified = result.Unified,
            VendorRef = result.VendorRef,
            Questions = result.Questions,
            IsFinalResult = result.IsFinalResult,
            Error = result.Success ? null : new DiagnosisAnalyzeHttpError
            {
                Code = result.ErrorCode ?? "ANALYZE_FAILED",
                Message = result.ErrorMessage ?? "分析失败"
            }
        });
    }

    [HttpPost("pulse/analyze")]
    [ProducesResponseType(typeof(DiagnosisAnalyzeHttpResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<DiagnosisAnalyzeHttpResponse>> PulseAnalyzeAsync(
        [FromBody] DiagnosisAnalyzeRequested input,
        CancellationToken cancellationToken)
    {
        EnsureRequest(input);
        input.Modality = "pulse";
        var result = await analyzeHandler.AnalyzeAsync(input, cancellationToken);
        return Ok(ToHttpResponse(input, result));
    }

    private static void EnsureRequest(DiagnosisAnalyzeRequested input)
    {
        if (string.IsNullOrWhiteSpace(input.RequestId))
        {
            input.RequestId = Guid.NewGuid().ToString("N");
        }
    }

    private static DiagnosisAnalyzeHttpResponse ToHttpResponse(DiagnosisAnalyzeRequested input, ModalityAnalyzeResult result) =>
        new()
        {
            RequestId = input.RequestId,
            SessionId = input.SessionId,
            Status = result.Success ? result.Status : "failed",
            Unified = result.Unified,
            VendorRef = result.VendorRef ?? result.VendorSessionRef,
            Questions = result.Questions,
            IsFinalResult = result.IsFinalResult,
            Error = result.Success ? null : new DiagnosisAnalyzeHttpError
            {
                Code = result.ErrorCode ?? "ANALYZE_FAILED",
                Message = result.ErrorMessage ?? "分析失败"
            }
        };
}
