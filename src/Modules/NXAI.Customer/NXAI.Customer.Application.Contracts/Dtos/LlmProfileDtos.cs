namespace NXAI.Customer.Application.Contracts.Dtos;

/// <summary>创建 LLM 模型</summary>
public class LlmProfileCreationDto : InputDto
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ProviderCode { get; set; } = string.Empty;
    public string ModelName { get; set; } = string.Empty;
    public string Endpoint { get; set; } = string.Empty;
    public string ConfigJson { get; set; } = "{}";
    public string SecretRef { get; set; } = string.Empty;
    public int SortNo { get; set; } = 10;
    public bool Status { get; set; } = true;
    public string Remark { get; set; } = string.Empty;
}

/// <summary>更新 LLM 模型</summary>
public class LlmProfileUpdationDto : LlmProfileCreationDto;

/// <summary>LLM 模型详情</summary>
public class LlmProfileDto : LlmProfileCreationDto
{
    public long Id { get; set; }
}

/// <summary>LLM 模型分页查询</summary>
public class LlmProfileSearchDto : SearchPagedDto
{
    public bool? Status { get; set; }
}

/// <summary>平台默认 LLM</summary>
public class LlmPlatformConfigDto
{
    public long? DefaultProfileId { get; set; }
    public string? DefaultProfileCode { get; set; }
    public string? DefaultProfileName { get; set; }
    public string? Endpoint { get; set; }
    public string? ModelName { get; set; }
}

public class LlmPlatformConfigSetDto : InputDto
{
    public long DefaultProfileId { get; set; }
}

/// <summary>客户绑定 LLM</summary>
public class LlmCustomerBindingCreationDto : InputDto
{
    public long CustomerId { get; set; }
    public long ProfileId { get; set; }
    public DateTime? EffectiveFrom { get; set; }
    public DateTime? ExpireAt { get; set; }
    public string Remark { get; set; } = string.Empty;
}

public class LlmCustomerBindingDto
{
    public long Id { get; set; }
    public long CustomerId { get; set; }
    public string? CustomerName { get; set; }
    public long ProfileId { get; set; }
    public string? ProfileCode { get; set; }
    public string? ProfileName { get; set; }
    public string? Endpoint { get; set; }
    public int Status { get; set; }
    public DateTime EffectiveFrom { get; set; }
    public DateTime? ExpireAt { get; set; }
    public string Remark { get; set; } = string.Empty;
}

public class LlmCustomerBindingSearchDto : SearchPagedDto
{
    public long? CustomerId { get; set; }
    public long? ProfileId { get; set; }
    public int? Status { get; set; }
}

/// <summary>客户生效 LLM（客户绑定优先，否则平台默认）</summary>
public class LlmEffectiveDto
{
    public long? CustomerId { get; set; }
    public bool HasBinding { get; set; }
    public string Scope { get; set; } = "platform";
    public long? ProfileId { get; set; }
    public string? ProfileCode { get; set; }
    public string? ProfileName { get; set; }
    public string? ProviderCode { get; set; }
    public string? ModelName { get; set; }
    public string? Endpoint { get; set; }
    public string? ConfigJson { get; set; }
}

/// <summary>推送到 Brain Config Store 的 LLM 镜像</summary>
public class LlmProfileBrainPushDto
{
    public long Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ProviderCode { get; set; } = string.Empty;
    public string ModelName { get; set; } = string.Empty;
    public string Endpoint { get; set; } = string.Empty;
    public string ConfigJson { get; set; } = "{}";
    public string SecretRef { get; set; } = string.Empty;
    public bool Enabled { get; set; } = true;
    public bool IsDefault { get; set; }
    public string Remark { get; set; } = string.Empty;
}
