using System.ComponentModel;

namespace NXAI.Customer.Application.Contracts.Enums;

/// <summary>
/// 客户种类
/// </summary>
public enum CustomerKind
{
    /// <summary>代理</summary>
    [Description("代理")]
    Agent = 1,

    /// <summary>门店</summary>
    [Description("门店")]
    Store = 2,

    /// <summary>企业/定制客户</summary>
    [Description("企业")]
    Enterprise = 3,

    /// <summary>C 端个人</summary>
    [Description("C端个人")]
    Retail = 4,
}
