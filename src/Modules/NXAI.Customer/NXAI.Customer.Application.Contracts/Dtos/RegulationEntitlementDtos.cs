using NXAI.Customer.Application.Contracts.Enums;

namespace NXAI.Customer.Application.Contracts.Dtos;

/// <summary>调理推荐权益规格（SKU 模板与运行时合并用）</summary>
public class RegulationEntitlementSpecDto
{
    public int MaxPoolSizePerCell { get; set; } = 5;
    public int MaxPickCount { get; set; } = 2;
    public List<string> AllowedPickModes { get; set; } = ["random"];
    public bool AllowWeight { get; set; }
    public bool AllowCustomPool { get; set; } = true;
}

/// <summary>收费包 SKU 创建</summary>
public class RegulationEntitlementSkuCreationDto : InputDto
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int DurationDays { get; set; } = 365;
    public RegulationEntitlementSpecDto EntitlementSpec { get; set; } = new();
    public RegulationEntitlementStackPolicy StackPolicy { get; set; } = RegulationEntitlementStackPolicy.Extend;
    public RegulationEntitlementSkuScope SkuScope { get; set; } = RegulationEntitlementSkuScope.Customer;
    public int SortNo { get; set; } = 10;
    public bool Status { get; set; } = true;
    public string Remark { get; set; } = string.Empty;
}

/// <summary>收费包 SKU 更新</summary>
public class RegulationEntitlementSkuUpdationDto : RegulationEntitlementSkuCreationDto;

/// <summary>收费包 SKU 详情</summary>
[Serializable]
public class RegulationEntitlementSkuDto : RegulationEntitlementSkuCreationDto
{
    public long Id { get; set; }
}

/// <summary>权益订单明细创建（手动开单）</summary>
public class RegulationEntitlementOrderLineCreationDto : InputDto
{
    public long SkuId { get; set; }
    public int Quantity { get; set; } = 1;
}

/// <summary>Console 手动创建权益订单</summary>
public class RegulationEntitlementOrderManualCreationDto : InputDto
{
    public long CustomerId { get; set; }
    public List<RegulationEntitlementOrderLineCreationDto> Lines { get; set; } = [];
    public string Remark { get; set; } = string.Empty;
}

/// <summary>权益订单明细</summary>
[Serializable]
public class RegulationEntitlementOrderLineDto
{
    public long Id { get; set; }
    public long OrderId { get; set; }
    public long SkuId { get; set; }
    public string SkuCode { get; set; } = string.Empty;
    public string SkuName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Amount { get; set; }
    public int DurationDays { get; set; }
    public RegulationEntitlementSpecDto EntitlementSpec { get; set; } = new();
    public RegulationEntitlementStackPolicy StackPolicy { get; set; }
}

/// <summary>权益订单详情</summary>
[Serializable]
public class RegulationEntitlementOrderDto
{
    public long Id { get; set; }
    public string OrderNo { get; set; } = string.Empty;
    public long CustomerId { get; set; }
    public string? CustomerName { get; set; }
    public RegulationEntitlementOrderSource Source { get; set; }
    public RegulationEntitlementOrderStatus Status { get; set; }
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; } = "CNY";
    public long? MallOrderId { get; set; }
    public string Remark { get; set; } = string.Empty;
    public DateTime? PaidTime { get; set; }
    public DateTime CreateTime { get; set; }
    public List<RegulationEntitlementOrderLineDto> Lines { get; set; } = [];
    public List<RegulationEntitlementGrantDto> Grants { get; set; } = [];
}

/// <summary>权益授予记录</summary>
[Serializable]
public class RegulationEntitlementGrantDto
{
    public long Id { get; set; }
    public long CustomerId { get; set; }
    public string? CustomerName { get; set; }
    public long SkuId { get; set; }
    public string? SkuName { get; set; }
    public long? OrderId { get; set; }
    public string? OrderNo { get; set; }
    public RegulationEntitlementSpecDto EntitlementSpec { get; set; } = new();
    public DateTime EffectiveFrom { get; set; }
    public DateTime? ExpireAt { get; set; }
    public RegulationEntitlementGrantStatus Status { get; set; }
    public RegulationEntitlementOrderSource Source { get; set; }
    public string Remark { get; set; } = string.Empty;
    public DateTime CreateTime { get; set; }
}

/// <summary>客户当前合并后的有效权益</summary>
[Serializable]
public class RegulationEntitlementEffectiveDto
{
    public long CustomerId { get; set; }
    public bool HasPaidEntitlement { get; set; }
    /// <summary>platform=平台默认配置；customer=客户付费 Grant</summary>
    public string Scope { get; set; } = "customer";
    public long? SkuId { get; set; }
    public string? SkuName { get; set; }
    public RegulationEntitlementSpecDto EntitlementSpec { get; set; } = new();
    public DateTime? LatestExpireAt { get; set; }
    public List<RegulationEntitlementGrantDto> ActiveGrants { get; set; } = [];
}

/// <summary>平台默认权益配置（单例，选择启用的收费包 SKU）</summary>
[Serializable]
public class RegulationEntitlementPlatformConfigDto
{
    public long? DefaultSkuId { get; set; }
    public string? DefaultSkuName { get; set; }
    public RegulationEntitlementSpecDto EntitlementSpec { get; set; } = new();
}

/// <summary>保存平台默认权益（选择收费包 SKU）</summary>
public class RegulationEntitlementPlatformConfigSaveDto : InputDto
{
    public long DefaultSkuId { get; set; }
}

/// <summary>撤销权益授予</summary>
public class RegulationEntitlementGrantRevokeDto : InputDto
{
    public string Remark { get; set; } = string.Empty;
}
