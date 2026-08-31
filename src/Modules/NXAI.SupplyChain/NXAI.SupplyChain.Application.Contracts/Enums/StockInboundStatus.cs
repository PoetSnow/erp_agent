using System.ComponentModel;

namespace NXAI.SupplyChain.Application.Contracts.Enums;

/// <summary>
/// 入库单状态
/// </summary>
public enum StockInboundStatus
{
    [Description("草稿")]
    Draft = 1,

    [Description("已过账")]
    Posted = 2,

    [Description("已取消")]
    Cancelled = 3,
}
