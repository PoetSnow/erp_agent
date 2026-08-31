using System.ComponentModel;

namespace NXAI.Product.Application.Contracts.Enums;

/// <summary>
/// 产品供应来源。
/// </summary>
public enum ProductSupplySource
{
    [Description("自制")]
    Manufactured = 1,

    [Description("外购")]
    Purchased = 2,

    [Description("自制且外购")]
    Both = 3,
}
