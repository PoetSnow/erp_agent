using NXAI.Infra.Repository;

namespace NXAI.SupplyChain.Domain.Entities;

/// <summary>
/// 库存流水
/// </summary>
public class StockTransaction : EfFullAuditEntity
{
    /// <summary>Transaction号最大长度。</summary>
    public static readonly int TransactionNo_MaxLength = 32;
    /// <summary>序列号最大长度。</summary>
    public static readonly int SerialNo_MaxLength = 64;
    /// <summary>备注最大长度。</summary>
    public static readonly int Remark_MaxLength = 256;

    /// <summary>Transaction号。</summary>
    public string? TransactionNo { get; set; }
    /// <summary>仓库 Id。</summary>
    public long WarehouseId { get; set; }
    /// <summary>物料 Id。</summary>
    public long? MaterialId { get; set; }
    /// <summary>产品 Id。</summary>
    public long? ProductId { get; set; }
    /// <summary>Transaction类型。</summary>
    public int TransactionType { get; set; }
    /// <summary>Biz类型。</summary>
    public int BizType { get; set; }
    /// <summary>Biz Doc Id。</summary>
    public long BizDocId { get; set; }
    /// <summary>Biz Doc Line Id。</summary>
    public long? BizDocLineId { get; set; }
    /// <summary>数量。</summary>
    public decimal Qty { get; set; }
    /// <summary>序列号。</summary>
    public string? SerialNo { get; set; }
    /// <summary>Before数量。</summary>
    public decimal? BeforeQty { get; set; }
    /// <summary>After数量。</summary>
    public decimal? AfterQty { get; set; }
    /// <summary>Transaction时间。</summary>
    public DateTime TransactionTime { get; set; }
    /// <summary>备注。</summary>
    public string Remark { get; set; } = string.Empty;
}
