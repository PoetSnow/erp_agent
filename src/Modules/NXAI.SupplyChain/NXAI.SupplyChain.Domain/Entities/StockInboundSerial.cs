using NXAI.Infra.Repository;

namespace NXAI.SupplyChain.Domain.Entities;

/// <summary>
/// 入库序列号（一物一码）
/// </summary>
public class StockInboundSerial : EfFullAuditEntity
{
    /// <summary>序列号最大长度。</summary>
    public static readonly int SerialNo_MaxLength = 64;
    /// <summary>备注最大长度。</summary>
    public static readonly int Remark_MaxLength = 256;

    /// <summary>成品入库单 Id。</summary>
    public long StockInboundId { get; set; }
    /// <summary>物料 Id。</summary>
    public long? MaterialId { get; set; }
    /// <summary>产品 Id。</summary>
    public long? ProductId { get; set; }
    /// <summary>序列号。</summary>
    public string SerialNo { get; set; } = string.Empty;
    /// <summary>仓库 Id。</summary>
    public long WarehouseId { get; set; }
    /// <summary>备注。</summary>
    public string Remark { get; set; } = string.Empty;
}
