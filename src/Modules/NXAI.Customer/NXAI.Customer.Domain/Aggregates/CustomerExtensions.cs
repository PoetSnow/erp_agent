using NXAI.Infra.Repository;

namespace NXAI.Customer.Domain.Aggregates;

/// <summary>
/// 客户私有化部署扩展（1:1，主键 = customerid）。
/// </summary>
public class CustomerPrivateDeploy : EfFullAuditEntity
{
    public static readonly int ApiBaseUrl_MaxLength = 256;
    public static readonly int ServerHost_MaxLength = 128;
    public static readonly int ProvisionApiKeyHash_MaxLength = 128;
    public static readonly int DbSecretRef_MaxLength = 128;
    public static readonly int Remark_MaxLength = 512;

    public string ApiBaseUrl { get; set; } = string.Empty;
    public string ServerHost { get; set; } = string.Empty;
    public int? ServerPort { get; set; }
    public string ProvisionApiKeyHash { get; set; } = string.Empty;
    public string DbSecretRef { get; set; } = string.Empty;
    public int SyncStatus { get; set; }
    public DateTime? LastSyncTime { get; set; }
    public string? ConfigJson { get; set; }
    public string Remark { get; set; } = string.Empty;
}

/// <summary>
/// 客户 API 密钥。
/// </summary>
public class CustomerApiKey : EfFullAuditEntity
{
    public static readonly int KeyPrefix_MaxLength = 16;
    public static readonly int KeyHash_MaxLength = 128;
    public static readonly int AllowedModalities_MaxLength = 256;
    public static readonly int Remark_MaxLength = 256;

    public long CustomerId { get; set; }
    public string KeyPrefix { get; set; } = string.Empty;
    public string KeyHash { get; set; } = string.Empty;
    public string AllowedModalities { get; set; } = string.Empty;
    public int DailyLimit { get; set; }
    public int Status { get; set; } = 1;
    public DateTime? ExpireTime { get; set; }
    public string Remark { get; set; } = string.Empty;
}

/// <summary>
/// 客户 API 调用记录。
/// </summary>
public class CustomerApiCallLog : EfEntity
{
    public static readonly int RequestId_MaxLength = 64;
    public static readonly int ApiPath_MaxLength = 128;
    public static readonly int Modality_MaxLength = 32;

    public long CustomerId { get; set; }
    public long? ApiKeyId { get; set; }
    public string RequestId { get; set; } = string.Empty;
    public string ApiPath { get; set; } = string.Empty;
    public string Modality { get; set; } = string.Empty;
    public int HttpStatus { get; set; }
    public int LatencyMs { get; set; }
    public bool Billable { get; set; } = true;
    public DateTime CreateTime { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// 计费模式字典。
/// </summary>
public class CustomerBillingMode : EfFullAuditEntity
{
    public static readonly int Code_MaxLength = 32;
    public static readonly int Name_MaxLength = 64;
    public static readonly int Remark_MaxLength = 256;

    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int RuleType { get; set; } = 1;
    public string? ConfigJson { get; set; }
    public int Status { get; set; } = 1;
    public string Remark { get; set; } = string.Empty;
}

/// <summary>
/// 客户计费账户（1:1，主键 = customerid）。
/// </summary>
public class CustomerBillingAccount : EfFullAuditEntity
{
    public long? BillingModeId { get; set; }
    public decimal Balance { get; set; }
    public string Currency { get; set; } = "CNY";
    public decimal CreditLimit { get; set; }
    public int Status { get; set; } = 1;
}

/// <summary>
/// 客户余额流水。
/// </summary>
public class CustomerBalanceTransaction : EfEntity
{
    public static readonly int RefNo_MaxLength = 64;
    public static readonly int Remark_MaxLength = 256;

    public long CustomerId { get; set; }
    public int TxnType { get; set; }
    public decimal Amount { get; set; }
    public decimal BalanceAfter { get; set; }
    public string RefNo { get; set; } = string.Empty;
    public string Remark { get; set; } = string.Empty;
    public long CreateBy { get; set; }
    public DateTime CreateTime { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// 客户登录账号（非主档）。
/// </summary>
public class CustomerAccount : EfFullAuditEntity
{
    public static readonly int LoginName_MaxLength = 64;
    public static readonly int PasswordHash_MaxLength = 128;
    public static readonly int OpenId_MaxLength = 64;
    public static readonly int UnionId_MaxLength = 64;

    public long CustomerId { get; set; }
    public string LoginName { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string OpenId { get; set; } = string.Empty;
    public string UnionId { get; set; } = string.Empty;
    public int Status { get; set; } = 1;
}
