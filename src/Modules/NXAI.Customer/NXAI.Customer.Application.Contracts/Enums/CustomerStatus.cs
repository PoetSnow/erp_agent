using System.ComponentModel;

namespace NXAI.Customer.Application.Contracts.Enums;

/// <summary>
/// 客户状态
/// </summary>
public enum CustomerStatus
{
    /// <summary>正常</summary>
    [Description("正常")]
    Active = 1,

    /// <summary>休眠</summary>
    [Description("休眠")]
    Inactive = 2,

    /// <summary>冻结</summary>
    [Description("冻结")]
    Frozen = 3,

    /// <summary>关闭</summary>
    [Description("关闭")]
    Closed = 4,
}
