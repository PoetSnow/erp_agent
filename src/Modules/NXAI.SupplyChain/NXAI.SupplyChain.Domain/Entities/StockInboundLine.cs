using NXAI.Infra.Repository;

namespace NXAI.SupplyChain.Domain.Entities;

/// <summary>
/// 入库单行（物料或成品）
/// </summary>
public class StockInboundLine : EfFullAuditEntity
{
    public const int LineTypeMaterial = 1;
    public const int LineTypeProduct = 2;

    /// <summary>备注最大长度。</summary>
    public static readonly int Remark_MaxLength = 256;

    /// <summary>成品入库单 Id。</summary>
    public long StockInboundId { get; set; }
    /// <summary>行号。</summary>
    public int LineNo { get; set; }
    /// <summary>Line类型。</summary>
    public int LineType { get; set; }
    /// <summary>物料 Id。</summary>
    public long? MaterialId { get; set; }
    /// <summary>产品 Id。</summary>
    public long? ProductId { get; set; }
    /// <summary>数量。</summary>
    public decimal Qty { get; set; }
    /// <summary>计量单位 Id。</summary>
    public long UomId { get; set; }
    /// <summary>Source Purchase Order Line Id。</summary>
    public long? SourcePurchaseOrderLineId { get; set; }
    /// <summary>备注。</summary>
    public string Remark { get; set; } = string.Empty;
}
