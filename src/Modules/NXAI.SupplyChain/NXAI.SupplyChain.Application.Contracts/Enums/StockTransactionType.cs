using System.ComponentModel;

namespace NXAI.SupplyChain.Application.Contracts.Enums;

/// <summary>
/// 库存流水方向
/// </summary>
public enum StockTransactionType
{
    [Description("入库")]
    In = 1,

    [Description("出库")]
    Out = 2,
}
