namespace NXAI.Customer.Application.Contracts.Options;

/// <summary>
/// Host 部署形态（平台 Central vs 私有化租户）。
/// </summary>
public enum HostDeploymentMode
{
    /// <summary>平台 Central 单体。</summary>
    Platform = 0,

    /// <summary>私有化租户 Host（Device + Customer 调理域）。</summary>
    PrivateTenant = 1,
}

/// <summary>
/// NXAI Host 部署配置（appsettings: NXAI:Deployment）。
/// </summary>
public sealed class NXAIDeploymentOptions
{
    public const string SectionName = "NXAI:Deployment";

    /// <summary>部署形态。</summary>
    public HostDeploymentMode Mode { get; set; } = HostDeploymentMode.Platform;

    /// <summary>是否为私有化租户 Host。</summary>
    public bool IsPrivateTenant => Mode == HostDeploymentMode.PrivateTenant;
}
