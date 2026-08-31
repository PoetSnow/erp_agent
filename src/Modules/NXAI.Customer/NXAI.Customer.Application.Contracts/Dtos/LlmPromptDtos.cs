namespace NXAI.Customer.Application.Contracts.Dtos;

/// <summary>创建 LLM 提示词（按营业域）</summary>
public class LlmPromptCreationDto : InputDto
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string BusinessDomain { get; set; } = string.Empty;
    public string SystemPrompt { get; set; } = string.Empty;
    public string UserPromptTemplate { get; set; } = string.Empty;
    public int SortNo { get; set; } = 10;
    public bool Status { get; set; } = true;
    public string Remark { get; set; } = string.Empty;
}

public class LlmPromptUpdationDto : LlmPromptCreationDto;

public class LlmPromptDto : LlmPromptCreationDto
{
    public long Id { get; set; }
}

public class LlmPromptSearchDto : SearchPagedDto
{
    public bool? Status { get; set; }
    public string? BusinessDomain { get; set; }
}

public class LlmPromptCustomerBindingCreationDto : InputDto
{
    public long CustomerId { get; set; }
    public long PromptId { get; set; }
    public DateTime? EffectiveFrom { get; set; }
    public DateTime? ExpireAt { get; set; }
    public string Remark { get; set; } = string.Empty;
}

public class LlmPromptCustomerBindingDto
{
    public long Id { get; set; }
    public long CustomerId { get; set; }
    public string? CustomerName { get; set; }
    public long PromptId { get; set; }
    public string? PromptCode { get; set; }
    public string? PromptName { get; set; }
    public string? BusinessDomain { get; set; }
    public int Status { get; set; }
    public DateTime EffectiveFrom { get; set; }
    public DateTime? ExpireAt { get; set; }
    public string Remark { get; set; } = string.Empty;
}

public class LlmPromptCustomerBindingSearchDto : SearchPagedDto
{
    public long? CustomerId { get; set; }
    public long? PromptId { get; set; }
    public int? Status { get; set; }
}

/// <summary>客户生效提示词（客户绑定优先，否则平台默认）</summary>
public class LlmPromptEffectiveDto
{
    public long? CustomerId { get; set; }
    public bool HasBinding { get; set; }
    /// <summary>customer | platform | none</summary>
    public string Scope { get; set; } = "none";
    public long? PromptId { get; set; }
    public string? PromptCode { get; set; }
    public string? PromptName { get; set; }
    public string? BusinessDomain { get; set; }
    public string? SystemPrompt { get; set; }
    public string? UserPromptTemplate { get; set; }
}

public class LlmPromptPlatformDefaultSetDto : InputDto
{
    public long DefaultPromptId { get; set; }
}

public class LlmPromptPlatformDefaultDto
{
    public long? DefaultPromptId { get; set; }
    public string? PromptCode { get; set; }
    public string? PromptName { get; set; }
    public string? BusinessDomain { get; set; }
}
