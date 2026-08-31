namespace NXAI.Integration.Application.Vendors.Config;

/// <summary>寻艾（XA）ConfigJson：SecretId / SecretKey / notifyUrl。</summary>
public sealed class XaVendorConfig
{
    public string SecretId { get; init; } = string.Empty;

    public string SecretKey { get; init; } = string.Empty;

    public string NotifyUrl { get; init; } = string.Empty;

    public bool HasCredentials =>
        !string.IsNullOrWhiteSpace(SecretId) && !string.IsNullOrWhiteSpace(SecretKey);
}
