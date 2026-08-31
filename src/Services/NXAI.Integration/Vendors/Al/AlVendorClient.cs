using NXAI.Integration.Application.Vendors.Config;
using NXAI.Integration.Application.Vendors.Al.Macrocura;

namespace NXAI.Integration.Application.Vendors.Al;

public sealed class AlVendorClient(AlGatewayApiClient inner) : IAlVendorClient
{
    public Task<AlApiResult> DiagnoseAsync(
        string endpoint,
        AlVendorConfig config,
        FaceTongueDetectRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(endpoint);
        if (!config.HasCredentials)
        {
            throw new InvalidOperationException("AL ConfigJson 缺少 AppKey/AppSecret");
        }

        return inner.DiagnoseAsync(
            endpoint,
            config.AppKey,
            config.AppSecret,
            config.AppCode,
            request,
            cancellationToken);
    }

    public Task<AlApiResult> GetReportAsync(
        string endpoint,
        AlVendorConfig config,
        FaceTongueReportRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(endpoint);
        if (!config.HasCredentials)
        {
            throw new InvalidOperationException("AL ConfigJson 缺少 AppKey/AppSecret");
        }

        return inner.GetReportAsync(
            endpoint,
            config.AppKey,
            config.AppSecret,
            config.AppCode,
            request,
            cancellationToken);
    }
}
