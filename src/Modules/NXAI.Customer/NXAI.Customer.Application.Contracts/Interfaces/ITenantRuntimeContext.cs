namespace NXAI.Customer.Application.Contracts.Interfaces;

/// <summary>
/// 私有化租户运行时锚点（来自 tn_runtime_config，Provision 写入）。
/// </summary>
public interface ITenantRuntimeContext
{
    /// <summary>平台商业客户 Id。</summary>
    long CustomerId { get; }

    /// <summary>租户编码。</summary>
    string TenantCode { get; }

    /// <summary>Brain API 根地址。</summary>
    string BrainBaseUrl { get; }

    /// <summary>Integration API 根地址。</summary>
    string IntegrationBaseUrl { get; }

    /// <summary>租户 Device API 根地址。</summary>
    string ApiBaseUrl { get; }

    /// <summary>是否已 Provision（配置可读）。</summary>
    bool IsConfigured { get; }
}
