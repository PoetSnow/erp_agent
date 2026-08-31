using NXAI.Infra.Repository;

namespace NXAI.Customer.Domain.Aggregates;

/// <summary>LLM 模型目录（可多台本地/云端；Console 维护）</summary>
public class LlmProfile : EfFullAuditEntity, ISoftDelete
{
    public static readonly int Code_MaxLength = 32;
    public static readonly int Name_MaxLength = 64;
    public static readonly int ProviderCode_MaxLength = 32;
    public static readonly int ModelName_MaxLength = 64;
    public static readonly int Endpoint_MaxLength = 512;
    public static readonly int SecretRef_MaxLength = 128;
    public static readonly int Remark_MaxLength = 512;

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
    public bool IsDeleted { get; set; }
}

/// <summary>平台默认 LLM（单例 id=1）</summary>
public class LlmPlatformConfig : EfEntity
{
    public long? DefaultProfileId { get; set; }
    /// <summary>平台默认提示词 → reg_llm_prompt.id</summary>
    public long? DefaultPromptId { get; set; }
    public long CreateBy { get; set; }
    public DateTime CreateTime { get; set; } = DateTime.UtcNow;
    public long ModifyBy { get; set; }
    public DateTime ModifyTime { get; set; } = DateTime.UtcNow;
}

/// <summary>客户绑定的 LLM（覆盖平台默认）</summary>
public class LlmCustomerBinding : EfFullAuditEntity
{
    public static readonly int Remark_MaxLength = 256;

    public long CustomerId { get; set; }
    public long ProfileId { get; set; }
    /// <summary>1=Active 2=Revoked</summary>
    public int Status { get; set; } = 1;
    public DateTime EffectiveFrom { get; set; } = DateTime.UtcNow;
    public DateTime? ExpireAt { get; set; }
    public string Remark { get; set; } = string.Empty;
}

/// <summary>LLM 提示词目录（按营业域配置；发布时打入调理快照）</summary>
public class LlmPrompt : EfFullAuditEntity, ISoftDelete
{
    public static readonly int Code_MaxLength = 32;
    public static readonly int Name_MaxLength = 64;
    public static readonly int BusinessDomain_MaxLength = 64;
    public static readonly int Remark_MaxLength = 512;

    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    /// <summary>营业域，如 clinic / pharmacy / wellness</summary>
    public string BusinessDomain { get; set; } = string.Empty;
    public string SystemPrompt { get; set; } = string.Empty;
    /// <summary>用户提示词模板，可含 {{pulse}} / {{facts}} 占位</summary>
    public string UserPromptTemplate { get; set; } = string.Empty;
    public int SortNo { get; set; } = 10;
    public bool Status { get; set; } = true;
    public string Remark { get; set; } = string.Empty;
    public bool IsDeleted { get; set; }
}

/// <summary>客户绑定的 LLM 提示词（覆盖平台默认）</summary>
public class LlmPromptCustomerBinding : EfFullAuditEntity
{
    public static readonly int Remark_MaxLength = 256;

    public long CustomerId { get; set; }
    public long PromptId { get; set; }
    /// <summary>1=Active 2=Revoked</summary>
    public int Status { get; set; } = 1;
    public DateTime EffectiveFrom { get; set; } = DateTime.UtcNow;
    public DateTime? ExpireAt { get; set; }
    public string Remark { get; set; } = string.Empty;
}
