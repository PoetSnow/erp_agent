using System.ComponentModel;

namespace NXAI.SupplyChain.Application.Contracts.Enums;

/// <summary>
/// 入库单类型
/// </summary>
public enum StockInboundType
{
    [Description("采购入库")]
    Purchase = 1,

    [Description("生产入库")]
    Production = 2,
}
