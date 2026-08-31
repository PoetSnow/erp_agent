using NXAI.Infra.Repository;

namespace NXAI.SupplyChain.Domain.Entities;

/// <summary>
/// 出库单序列号
/// </summary>
public class StockOutboundSerial : EfBasicAuditEntity
{
    /// <summary>序列号最大长度。</summary>
    public static readonly int SerialNo_MaxLength = 64;

    /// <summary>Stock Outbound Id。</summary>
    public long StockOutboundId { get; set; }
    /// <summary>Stock Outbound Line Id。</summary>
    public long StockOutboundLineId { get; set; }
    /// <summary>产品 Id。</summary>
    public long ProductId { get; set; }
    /// <summary>序列号。</summary>
    public string SerialNo { get; set; } = string.Empty;
    /// <summary>库存序列号档案 Id。</summary>
    public long? InventorySerialId { get; set; }
}
