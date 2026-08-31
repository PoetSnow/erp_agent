using System.ComponentModel;

namespace NXAI.Product.Application.Contracts.Enums;

/// <summary>
/// BOM 明细子件类型。
/// </summary>
public enum BomLineType
{
    [Description("物料")]
    Material = 1,

    [Description("产品")]
    Product = 2,
}
