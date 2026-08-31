namespace NXAI.Integration.Application.Vendors.Config;

/// <summary>普惠本地脉诊（PF）ConfigJson 预留（DLL 路径等）；本期可空。</summary>
public sealed class PfVendorConfig
{
    /// <summary>可选：相对或绝对 native 目录；空则使用进程默认目录。</summary>
    public string? NativeDirectory { get; init; }
}
