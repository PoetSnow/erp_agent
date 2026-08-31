using System.ComponentModel;

namespace NXAI.SupplyChain.Application.Contracts.Enums;

/// <summary>
/// 序列号库存档案状态
/// </summary>
public enum InventorySerialStatus
{
    [Description("在库")]
    InStock = 1,

    [Description("已领料")]
    Issued = 2,

    [Description("已组装")]
    Assembled = 3,

    [Description("已退料")]
    Returned = 4,

    [Description("已售出")]
    Sold = 5,

    [Description("已退供应商")]
    ReturnedToSupplier = 6,
}
