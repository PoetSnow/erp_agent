using System.ComponentModel;

namespace NXAI.Customer.Application.Contracts.Enums;

/// <summary>
/// 客户类型
/// </summary>
public enum CustomerType
{
    /// <summary>B 端（经销/门店/企业）</summary>
    [Description("B端")]
    Business = 1,

    /// <summary>C 端个人</summary>
    [Description("C端")]
    Consumer = 2,
}
