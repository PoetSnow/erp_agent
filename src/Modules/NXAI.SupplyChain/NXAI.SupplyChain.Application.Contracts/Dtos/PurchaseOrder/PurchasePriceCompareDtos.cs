namespace NXAI.SupplyChain.Application.Contracts.Dtos.PurchaseOrder;

/// <summary>采购历史价比对查询。</summary>
public class PurchasePriceCompareQueryDto
{
    /// <summary>物料 Id（与 ProductId 二选一）。</summary>
    public long? MaterialId { get; set; }

    /// <summary>产品/半成品 Id（与 MaterialId 二选一）。</summary>
    public long? ProductId { get; set; }

    /// <summary>最多返回历史行数（默认 30，上限 100）。</summary>
    public int Top { get; set; } = 30;
}

/// <summary>采购历史价比对结果（明细 + 按供应商汇总）。</summary>
[Serializable]
public class PurchasePriceCompareResultDto
{
    public long? MaterialId { get; set; }
    public long? ProductId { get; set; }

    /// <summary>近期历史采购明细（按下单日倒序）。</summary>
    public List<PurchasePriceCompareItemDto> Items { get; set; } = [];

    /// <summary>按供应商汇总：最低/最高/最近价，便于比价。</summary>
    public List<PurchasePriceCompareSupplierSummaryDto> BySupplier { get; set; } = [];
}

/// <summary>单次历史采购价明细。</summary>
[Serializable]
public class PurchasePriceCompareItemDto
{
    public long PurchaseOrderId { get; set; }
    public string OrderNo { get; set; } = string.Empty;
    public long SupplierId { get; set; }
    public string SupplierCode { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; }
    public int Status { get; set; }
    public int LineType { get; set; }
    public long? MaterialId { get; set; }
    public long? ProductId { get; set; }
    public decimal Qty { get; set; }
    public decimal? UnitPrice { get; set; }
}

/// <summary>按供应商的价格汇总。</summary>
[Serializable]
public class PurchasePriceCompareSupplierSummaryDto
{
    public long SupplierId { get; set; }
    public string SupplierCode { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public int SampleCount { get; set; }
    public decimal? MinUnitPrice { get; set; }
    public decimal? MaxUnitPrice { get; set; }
    public decimal? AvgUnitPrice { get; set; }
    public decimal? LastUnitPrice { get; set; }
    public DateTime? LastOrderDate { get; set; }
}
