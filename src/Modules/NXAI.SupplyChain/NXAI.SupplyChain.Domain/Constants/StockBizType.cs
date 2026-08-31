namespace NXAI.SupplyChain.Domain.Constants;

/// <summary>
/// 库存流水业务类型（与 sc_stock_transaction.biz_type 一致）
/// </summary>
public enum StockBizType
{
    PurchaseInbound = 1,
    ProductionInbound = 2,
    ProductionIssue = 3,
    PurchaseReturn = 4,
    MaterialReturn = 5,
    SalesOutbound = 6,
}
