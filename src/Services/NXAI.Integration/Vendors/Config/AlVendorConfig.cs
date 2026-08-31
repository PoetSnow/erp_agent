namespace NXAI.Integration.Application.Vendors.Config;

/// <summary>阿里/Macrocura（AL）ConfigJson：AppKey / AppSecret / AppCode。</summary>
public sealed class AlVendorConfig
{
    public string AppKey { get; init; } = string.Empty;

    public string AppSecret { get; init; } = string.Empty;

    public string AppCode { get; init; } = string.Empty;

    public bool HasCredentials =>
        !string.IsNullOrWhiteSpace(AppKey) && !string.IsNullOrWhiteSpace(AppSecret);
}
