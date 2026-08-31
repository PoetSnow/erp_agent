using System.ComponentModel;

namespace NXAI.SupplyChain.Application.Contracts.Enums;

/// <summary>
/// 库存流水业务类型（与 sc_stock_transaction.biz_type 一致）
/// </summary>
public enum StockBizType
{
    [Description("采购入库")]
    PurchaseInbound = 1,

    [Description("生产入库")]
    ProductionInbound = 2,

    [Description("生产领料")]
    ProductionIssue = 3,

    [Description("采购退货")]
    PurchaseReturn = 4,

    [Description("生产退料")]
    MaterialReturn = 5,

    [Description("销售出库")]
    SalesOutbound = 6,
}
