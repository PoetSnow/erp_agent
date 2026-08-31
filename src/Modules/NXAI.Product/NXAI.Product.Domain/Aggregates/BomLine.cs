using NXAI.Infra.Repository;

namespace NXAI.Product.Domain.Aggregates;

/// <summary>
/// BOM 明细行。
/// </summary>
public class BomLine : EfFullAuditEntity
{
    /// <summary>BOM Id。</summary>
    public long BomId { get; set; }

    /// <summary>
    /// 子件类型（见 Application.Contracts.Enums.BomLineType）
    /// </summary>
    public int LineType { get; set; }

    /// <summary>物料 Id。</summary>
    public long? MaterialId { get; set; }
    /// <summary>产品 Id。</summary>
    public long? ProductId { get; set; }
    /// <summary>数量。</summary>
    public decimal Qty { get; set; }
    /// <summary>计量单位 Id。</summary>
    public long UomId { get; set; }
    /// <summary>损耗率。</summary>
    public decimal LossRate { get; set; }
    /// <summary>是否Optional。</summary>
    public bool IsOptional { get; set; }
    /// <summary>排序号。</summary>
    public int SortNo { get; set; }
}
