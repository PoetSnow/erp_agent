using NXAI.Infra.Repository;

namespace NXAI.Customer.Domain.Aggregates;

/// <summary>调理推荐收费包 SKU（平台 Console 可维护）</summary>
public class RegulationEntitlementSku : EfFullAuditEntity, ISoftDelete
{
    public static readonly int Code_MaxLength = 32;
    public static readonly int Name_MaxLength = 64;
    public static readonly int Remark_MaxLength = 256;

    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int DurationDays { get; set; } = 365;
    public string EntitlementSpecJson { get; set; } = "{}";
    public int StackPolicy { get; set; } = 2;
    public int SortNo { get; set; } = 10;
    public bool Status { get; set; } = true;
    /// <summary>1=平台专属 2=客户售卖</summary>
    public int SkuScope { get; set; } = 2;
    public string Remark { get; set; } = string.Empty;
    public bool IsDeleted { get; set; }
}

/// <summary>平台默认调理权益配置（单例 id=1，指向启用的收费包 SKU）</summary>
public class RegulationEntitlementPlatformConfig : EfEntity
{
    public long? DefaultSkuId { get; set; }
    public long CreateBy { get; set; }
    public DateTime CreateTime { get; set; } = DateTime.UtcNow;
    public long ModifyBy { get; set; }
    public DateTime ModifyTime { get; set; } = DateTime.UtcNow;
}

/// <summary>调理推荐权益订单（Console 手动开单；后续对接 mall_order）</summary>
public class RegulationEntitlementOrder : EfFullAuditEntity
{
    public static readonly int OrderNo_MaxLength = 32;
    public static readonly int Currency_MaxLength = 8;
    public static readonly int Remark_MaxLength = 512;

    public string OrderNo { get; set; } = string.Empty;
    public long CustomerId { get; set; }
    public int Source { get; set; } = 1;
    public int Status { get; set; } = 2;
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; } = "CNY";
    public long? MallOrderId { get; set; }
    public string Remark { get; set; } = string.Empty;
    public DateTime? PaidTime { get; set; }
}

/// <summary>调理推荐权益订单明细</summary>
public class RegulationEntitlementOrderLine : EfEntity
{
    public static readonly int SkuCode_MaxLength = 32;
    public static readonly int SkuName_MaxLength = 64;

    public long OrderId { get; set; }
    public long SkuId { get; set; }
    public string SkuCode { get; set; } = string.Empty;
    public string SkuName { get; set; } = string.Empty;
    public int Quantity { get; set; } = 1;
    public decimal UnitPrice { get; set; }
    public decimal Amount { get; set; }
    public int DurationDays { get; set; } = 365;
    public string EntitlementSpecJson { get; set; } = "{}";
    public int StackPolicy { get; set; } = 2;
    public DateTime CreateTime { get; set; } = DateTime.UtcNow;
}

/// <summary>调理推荐权益授予（订单履约终点）</summary>
public class RegulationEntitlementGrant : EfFullAuditEntity
{
    public static readonly int Remark_MaxLength = 256;

    public long CustomerId { get; set; }
    public long SkuId { get; set; }
    public long? OrderId { get; set; }
    public long? OrderLineId { get; set; }
    public string SpecJson { get; set; } = "{}";
    public DateTime EffectiveFrom { get; set; } = DateTime.UtcNow;
    public DateTime? ExpireAt { get; set; }
    public int Status { get; set; } = 1;
    public int Source { get; set; } = 1;
    public string Remark { get; set; } = string.Empty;
}
