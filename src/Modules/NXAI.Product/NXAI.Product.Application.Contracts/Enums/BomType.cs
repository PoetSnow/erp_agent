using System.ComponentModel;

namespace NXAI.Product.Application.Contracts.Enums;

/// <summary>
/// BOM 用途类型。
/// </summary>
public enum BomType
{
    [Description("生产BOM")]
    Manufacturing = 1,

    [Description("销售套装")]
    SalesKit = 2,
}
