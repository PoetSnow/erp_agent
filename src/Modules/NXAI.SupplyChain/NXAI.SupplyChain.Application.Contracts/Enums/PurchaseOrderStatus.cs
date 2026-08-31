using System.ComponentModel;

namespace NXAI.SupplyChain.Application.Contracts.Enums;

/// <summary>
/// 采购订单状态
/// </summary>
public enum PurchaseOrderStatus
{
    /// <summary>
    /// 草稿（可编辑明细）
    /// </summary>
    [Description("草稿")]
    Draft = 1,

    /// <summary>
    /// 已确认（可采购入库）
    /// </summary>
    [Description("已确认")]
    Confirmed = 2,

    /// <summary>
    /// 部分到货
    /// </summary>
    [Description("部分到货")]
    PartialReceived = 3,

    /// <summary>
    /// 已完成
    /// </summary>
    [Description("已完成")]
    Completed = 4,

    /// <summary>
    /// 已取消
    /// </summary>
    [Description("已取消")]
    Cancelled = 5,
}
