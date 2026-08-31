namespace NXAI.Customer.Application.Contracts.Enums;

/// <summary>私有化部署同步状态</summary>
public enum CustomerPrivateDeploySyncStatus
{
    Unknown = 0,
    Ok = 1,
    Failed = 2,
}

/// <summary>API 密钥状态</summary>
public enum CustomerApiKeyStatus
{
    Active = 1,
    Disabled = 2,
}

/// <summary>计费规则类型</summary>
public enum CustomerBillingRuleType
{
    PrepaidBalance = 1,
    PerRequest = 2,
    MonthlyFlat = 3,
}

/// <summary>余额流水类型</summary>
public enum CustomerBalanceTxnType
{
    TopUp = 1,
    Deduct = 2,
    Adjust = 3,
}
