using NXAI.Integration.Application.Vendors.Config;
using NXAI.Integration.Application.Vendors.Al.Macrocura;

namespace NXAI.Integration.Application.Vendors.Al;

/// <summary>AL 面舌 HTTP 客户端（阿里云网关签名；凭证来自快照 ConfigJson）。</summary>
public interface IAlVendorClient
{
    Task<AlApiResult> DiagnoseAsync(
        string endpoint,
        AlVendorConfig config,
        FaceTongueDetectRequest request,
        CancellationToken cancellationToken = default);

    Task<AlApiResult> GetReportAsync(
        string endpoint,
        AlVendorConfig config,
        FaceTongueReportRequest request,
        CancellationToken cancellationToken = default);
}
