using System.ComponentModel;

namespace NXAI.Customer.Application.Contracts.Enums;

/// <summary>
/// 调理方案模板作用域
/// </summary>
public enum RegulationTemplateScopeType
{
    /// <summary>
    /// 平台通用默认模板
    /// </summary>
    [Description("平台默认")]
    Global = 1,

    /// <summary>
    /// Legacy 客户专属模板
    /// </summary>
    [Description("客户专属")]
    Customer = 2,
}
