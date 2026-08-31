using NXAI.Infra.Repository;

namespace NXAI.Customer.Domain.Aggregates;

/// <summary>
/// Legacy B 端客户档案（历史系统过渡；新 C 端走 portal_user）。
/// </summary>
public class CustomerProfile : EfFullAuditEntity, ISoftDelete
{
    public static readonly int Code_MaxLength = 32;
    public static readonly int Name_MaxLength = 128;
    public static readonly int Mobile_MaxLength = 20;
    public static readonly int ContactName_MaxLength = 64;
    public static readonly int Email_MaxLength = 64;
    public static readonly int RegionCode_MaxLength = 12;
    public static readonly int Address_MaxLength = 256;
    public static readonly int SourceRef_MaxLength = 64;
    public static readonly int Remark_MaxLength = 512;

    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int CustomerType { get; set; }
    public int CustomerKind { get; set; }
    public long? ParentCustomerId { get; set; }
    public string Mobile { get; set; } = string.Empty;
    public string ContactName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string RegionCode { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public int CustomerStatus { get; set; } = 1;
    public bool IsCustomized { get; set; }
    public bool IsPrivateDeploy { get; set; }
    public bool OpenApiEnabled { get; set; }
    public bool AdminEnabled { get; set; }
    public int SourceType { get; set; } = 1;
    public string SourceRef { get; set; } = string.Empty;
    public string Remark { get; set; } = string.Empty;
    public bool IsDeleted { get; set; }
}
