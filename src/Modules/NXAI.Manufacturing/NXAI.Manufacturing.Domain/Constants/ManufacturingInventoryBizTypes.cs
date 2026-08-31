namespace NXAI.Manufacturing.Domain.Constants;

/// <summary>
/// 与供应链 <c>StockBizType</c> 对齐的库存业务类型常量（Manufacturing 过账侧引用）。
/// </summary>
public static class ManufacturingInventoryBizTypes
{
    /// <summary>生产领料（出库）。</summary>
    public const int ProductionIssue = 3;

    /// <summary>生产退料（入库）。</summary>
    public const int MaterialReturn = 5;
}
