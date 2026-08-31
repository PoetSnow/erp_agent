using NXAI.Shared.Application.Contracts.Dtos;

namespace NXAI.Devices.Application.Contracts.Dtos;

public sealed class CreateDiagnosisSessionDto : InputDto
{
    public string? Gender { get; set; }
    public string? Remark { get; set; }
}

public sealed class BindDiagnosisSessionAssetsDto : InputDto
{
    public string ImageFrontUrl { get; set; } = string.Empty;
    public string? ImageBottomUrl { get; set; }
}

public sealed class BindPulsePayloadDto : InputDto
{
    /// <summary>脉诊原始 JSON（设备采集或厂商回调）。</summary>
    public string PulsePayload { get; set; } = string.Empty;
}

public sealed class SubmitFaceAnswersDto : InputDto
{
    public List<FaceAnswerItemDto> Answers { get; set; } = [];
}

public sealed class FaceAnswerItemDto
{
    public string SubjectId { get; set; } = string.Empty;
    public string? SubjectTitle { get; set; }
    public string? AnswerCode { get; set; }
    public string? AnswerText { get; set; }
}

public class DiagnosisSubmitResultDto
{
    public long SessionId { get; set; }
    public int Status { get; set; }
    public string RequestId { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}

/// <summary>兼容旧 API 响应类型。</summary>
public sealed class TongueDiagnosisSubmitResultDto : DiagnosisSubmitResultDto;

public class DiagnosisSessionDetailDto
{
    public long SessionId { get; set; }
    public long? RouteId => SessionId;
    public int Modality { get; set; }
    public int Status { get; set; }
    public string? RequestId { get; set; }
    public string? ErrorCode { get; set; }
    public string? ErrorMessage { get; set; }
    /// <summary>AI 报告原始 JSON（设备域不依赖 AI 模型结构）。</summary>
    public string? ReportJson { get; set; }
    public string? QuestionsJson { get; set; }
    public string? ImageFrontUrl { get; set; }
    public string? ImageBottomUrl { get; set; }
    public string? PulsePayloadJson { get; set; }
    public string? VendorRef { get; set; }
    public DateTime? CompletedAt { get; set; }
}

/// <summary>兼容旧 API 响应类型。</summary>
public sealed class TongueDiagnosisSessionDetailDto : DiagnosisSessionDetailDto;
