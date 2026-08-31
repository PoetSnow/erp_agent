namespace NXAI.Customer.Application.Contracts.Enums;

/// <summary>调理推荐权益订单来源</summary>
public enum RegulationEntitlementOrderSource
{
    Console = 1,
    MiniProgram = 2,
    Mall = 3,
}

/// <summary>调理推荐权益订单状态</summary>
public enum RegulationEntitlementOrderStatus
{
    Draft = 1,
    Paid = 2,
    Cancelled = 3,
    Refunded = 4,
}

/// <summary>权益叠加策略</summary>
public enum RegulationEntitlementStackPolicy
{
    Replace = 1,
    Extend = 2,
    Upgrade = 3,
}

/// <summary>调理推荐权益授予状态</summary>
public enum RegulationEntitlementGrantStatus
{
    Active = 1,
    Expired = 2,
    Revoked = 3,
}

/// <summary>收费包 SKU 作用域</summary>
public enum RegulationEntitlementSkuScope
{
    /// <summary>平台专属：仅用于平台默认权益配置，客户不可见、不可开单</summary>
    Platform = 1,
    /// <summary>客户售卖：权益订单 / 小程序商城</summary>
    Customer = 2,
}
