using NXAI.Infra.Repository;

namespace NXAI.Customer.Domain.Aggregates.Tenant;

/// <summary>
/// 租户运行时配置（tn_runtime_config，Provision 写入）。
/// </summary>
public class TenantRuntimeConfig : EfFullAuditEntity
{
    public static readonly int TenantCode_MaxLength = 32;
    public static readonly int ServiceRegionCode_MaxLength = 16;
    public static readonly int ApiBaseUrl_MaxLength = 256;
    public static readonly int IntegrationBaseUrl_MaxLength = 256;
    public static readonly int BrainBaseUrl_MaxLength = 256;
    public static readonly int UploadBaseUrl_MaxLength = 256;
    public static readonly int LlmProfileCode_MaxLength = 32;
    public static readonly int Remark_MaxLength = 512;

    public long CustomerId { get; set; }
    public string TenantCode { get; set; } = string.Empty;
    public long ServiceRegionId { get; set; }
    public string ServiceRegionCode { get; set; } = string.Empty;
    public string ApiBaseUrl { get; set; } = string.Empty;
    public string IntegrationBaseUrl { get; set; } = string.Empty;
    public string BrainBaseUrl { get; set; } = string.Empty;
    public string UploadBaseUrl { get; set; } = string.Empty;
    public string LlmProfileCode { get; set; } = string.Empty;
    public string? LlmConfigJson { get; set; }
    public long ProvisionVersion { get; set; }
    public DateTime? ProvisionedAt { get; set; }
    public int Status { get; set; } = 1;
    public string Remark { get; set; } = string.Empty;
}
