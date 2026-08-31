using NXAI.Integration.Application.Vendors.Config;

namespace NXAI.Integration.Application.Vendors.Xa;

/// <summary>
/// 寻艾客户端骨架：校验快照配置齐全，协议细节待文档后补。
/// </summary>
public sealed class XaVendorClient : IXaVendorClient
{
    public Task<XaApiResult> DiagnoseAsync(
        string endpoint,
        XaVendorConfig config,
        XaFaceTongueRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(endpoint))
        {
            return Task.FromResult(XaApiResult.Pending("XA Endpoint 为空"));
        }

        if (!config.HasCredentials)
        {
            return Task.FromResult(XaApiResult.Pending("XA ConfigJson 缺少 SecretId/SecretKey"));
        }

        _ = request;
        return Task.FromResult(XaApiResult.Pending(
            "寻艾（XA）HTTP 对接待文档补齐；Endpoint/凭证已从快照就绪，暂不发起真实调用"));
    }

    public Task<XaApiResult> GetReportAsync(
        string endpoint,
        XaVendorConfig config,
        XaFaceTongueReportRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(endpoint))
        {
            return Task.FromResult(XaApiResult.Pending("XA Endpoint 为空"));
        }

        if (!config.HasCredentials)
        {
            return Task.FromResult(XaApiResult.Pending("XA ConfigJson 缺少 SecretId/SecretKey"));
        }

        _ = request;
        return Task.FromResult(XaApiResult.Pending(
            "寻艾（XA）报告接口待文档补齐；Endpoint/凭证已从快照就绪，暂不发起真实调用"));
    }
}
