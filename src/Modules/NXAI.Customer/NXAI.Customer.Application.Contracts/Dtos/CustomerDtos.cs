using NXAI.Customer.Application.Contracts.Enums;

namespace NXAI.Customer.Application.Contracts.Dtos;

/// <summary>
/// 历史客户创建参数
/// </summary>
public class CustomerCreationDto : InputDto
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public CustomerType CustomerType { get; set; } = CustomerType.Business;
    public CustomerKind CustomerKind { get; set; } = CustomerKind.Store;
    public long? ParentCustomerId { get; set; }
    public string Mobile { get; set; } = string.Empty;
    public string ContactName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string RegionCode { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public CustomerStatus CustomerStatus { get; set; } = CustomerStatus.Active;
    public bool IsCustomized { get; set; }
    public bool IsPrivateDeploy { get; set; }
    public bool OpenApiEnabled { get; set; }
    public bool AdminEnabled { get; set; }
    public CustomerSourceType SourceType { get; set; } = CustomerSourceType.Manual;
    public string SourceRef { get; set; } = string.Empty;
    public string Remark { get; set; } = string.Empty;
}

public class CustomerUpdationDto : CustomerCreationDto;

[Serializable]
public class CustomerDto : CustomerCreationDto
{
    public long Id { get; set; }
}

/// <summary>
/// 客户简要信息（下拉选项）
/// </summary>
public class CustomerOptionDto
{
    public long Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public CustomerKind CustomerKind { get; set; }
}

/// <summary>
/// 私有化部署扩展
/// </summary>
public class CustomerPrivateDeployDto
{
    public long CustomerId { get; set; }
    public string ApiBaseUrl { get; set; } = string.Empty;
    public string ServerHost { get; set; } = string.Empty;
    public int? ServerPort { get; set; }
    public string DbSecretRef { get; set; } = string.Empty;
    public CustomerPrivateDeploySyncStatus SyncStatus { get; set; }
    public DateTime? LastSyncTime { get; set; }
    public string? ConfigJson { get; set; }
    public string Remark { get; set; } = string.Empty;
}

public class CustomerPrivateDeploySaveDto
{
    public string ApiBaseUrl { get; set; } = string.Empty;
    public string ServerHost { get; set; } = string.Empty;
    public int? ServerPort { get; set; }
    public string DbSecretRef { get; set; } = string.Empty;
    public string? ConfigJson { get; set; }
    public string Remark { get; set; } = string.Empty;
}

public class CustomerApiKeyDto
{
    public long Id { get; set; }
    public long CustomerId { get; set; }
    public string KeyPrefix { get; set; } = string.Empty;
    public string AllowedModalities { get; set; } = string.Empty;
    public int DailyLimit { get; set; }
    public CustomerApiKeyStatus Status { get; set; }
    public DateTime? ExpireTime { get; set; }
    public string Remark { get; set; } = string.Empty;
}

public class CustomerApiKeyCreationDto
{
    public string AllowedModalities { get; set; } = string.Empty;
    public int DailyLimit { get; set; }
    public DateTime? ExpireTime { get; set; }
    public string Remark { get; set; } = string.Empty;
}

/// <summary>创建 API Key 后仅返回一次明文。</summary>
public class CustomerApiKeyCreatedDto : CustomerApiKeyDto
{
    public string PlainKey { get; set; } = string.Empty;
}

public class CustomerApiCallLogDto
{
    public long Id { get; set; }
    public long CustomerId { get; set; }
    public long? ApiKeyId { get; set; }
    public string RequestId { get; set; } = string.Empty;
    public string ApiPath { get; set; } = string.Empty;
    public string Modality { get; set; } = string.Empty;
    public int HttpStatus { get; set; }
    public int LatencyMs { get; set; }
    public bool Billable { get; set; }
    public DateTime CreateTime { get; set; }
}

public class CustomerBillingModeDto
{
    public long Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public CustomerBillingRuleType RuleType { get; set; }
    public string? ConfigJson { get; set; }
    public int Status { get; set; }
    public string Remark { get; set; } = string.Empty;
}

public class CustomerBillingAccountDto
{
    public long CustomerId { get; set; }
    public long? BillingModeId { get; set; }
    public string? BillingModeName { get; set; }
    public decimal Balance { get; set; }
    public string Currency { get; set; } = "CNY";
    public decimal CreditLimit { get; set; }
    public int Status { get; set; }
}

public class CustomerBillingAccountSaveDto
{
    public long? BillingModeId { get; set; }
    public decimal CreditLimit { get; set; }
    public int Status { get; set; } = 1;
}

public class CustomerBalanceTopUpDto
{
    public decimal Amount { get; set; }
    public string RefNo { get; set; } = string.Empty;
    public string Remark { get; set; } = string.Empty;
}

public class CustomerBalanceTransactionDto
{
    public long Id { get; set; }
    public long CustomerId { get; set; }
    public CustomerBalanceTxnType TxnType { get; set; }
    public decimal Amount { get; set; }
    public decimal BalanceAfter { get; set; }
    public string RefNo { get; set; } = string.Empty;
    public string Remark { get; set; } = string.Empty;
    public DateTime CreateTime { get; set; }
}

public class CustomerApiCallLogSearchDto : SearchPagedDto
{
    public long CustomerId { get; set; }
}

public class CustomerBalanceTransactionSearchDto : SearchPagedDto
{
    public long CustomerId { get; set; }
}
