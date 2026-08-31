using System.ComponentModel;

namespace NXAI.Customer.Application.Contracts.Enums;

/// <summary>
/// 客户来源
/// </summary>
public enum CustomerSourceType
{
    /// <summary>运营创建</summary>
    [Description("运营创建")]
    Manual = 1,

    /// <summary>激活创建</summary>
    [Description("激活创建")]
    Activation = 2,

    /// <summary>建单绑定</summary>
    [Description("建单绑定")]
    OrderBinding = 3,

    /// <summary>手工补录/迁移</summary>
    [Description("手工补录")]
    LegacyImport = 4,
}
