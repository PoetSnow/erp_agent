using NXAI.Integration.Application.Vendors.Config;

namespace NXAI.Integration.Application.Vendors.Xa;

/// <summary>寻艾（XA）面舌 HTTP 客户端（签名一套；凭证来自快照 ConfigJson）。</summary>
public interface IXaVendorClient
{
    Task<XaApiResult> DiagnoseAsync(
        string endpoint,
        XaVendorConfig config,
        XaFaceTongueRequest request,
        CancellationToken cancellationToken = default);

    Task<XaApiResult> GetReportAsync(
        string endpoint,
        XaVendorConfig config,
        XaFaceTongueReportRequest request,
        CancellationToken cancellationToken = default);
}

/// <summary>寻艾面/舌检测请求（字段待对接文档补齐；骨架阶段仅占位）。</summary>
public sealed class XaFaceTongueRequest
{
    /// <summary>1=面诊 2=舌诊（与现有 AL scene 约定对齐，便于上层统一）。</summary>
    public int Scene { get; init; }

    public string? FrontImage { get; init; }

    public string? BottomImage { get; init; }

    public string? Gender { get; init; }
}

public sealed class XaFaceTongueReportRequest
{
    public string? SessionId { get; init; }

    public IReadOnlyList<XaFaceTongueReportAnswer> Answers { get; init; } = [];
}

public sealed class XaFaceTongueReportAnswer
{
    public string? Name { get; init; }

    public string? Value { get; init; }
}

public sealed class XaApiResult
{
    public const string PendingCode = "XA_VENDOR_PENDING";

    public bool IsImplementationPending { get; init; }

    public string Message { get; init; } = string.Empty;

    public static XaApiResult Pending(string detail) => new()
    {
        IsImplementationPending = true,
        Message = detail
    };
}
