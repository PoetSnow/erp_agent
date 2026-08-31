using NXAI.Infra.Repository;
using NXAI.Shared.Domain.Entities;
using NXAI.SupplyChain.Domain.Exceptions;
using NXAI.SupplyChain.Domain.Models;

namespace NXAI.SupplyChain.Domain.Aggregates;

/// <summary>
/// 采购订单明细（聚合内实体）。
/// </summary>
public class PurchaseOrderLine : AggregateRootWithFullAuditInfo
{
    public const int LineTypeMaterial = 1;
    public const int LineTypeProduct = 2;

    /// <summary>备注最大长度。</summary>
    public static readonly int Remark_MaxLength = 256;
    /// <summary>Idempotency Key最大长度。</summary>
    public static readonly int IdempotencyKey_MaxLength = 64;

    private PurchaseOrderLine()
    {
    }

    /// <summary>Purchase Order Id。</summary>
    public long PurchaseOrderId { get; private set; }
    /// <summary>行号。</summary>
    public int LineNo { get; private set; }
    /// <summary>Line类型。</summary>
    public int LineType { get; private set; }
    /// <summary>物料 Id。</summary>
    public long? MaterialId { get; private set; }
    /// <summary>产品 Id。</summary>
    public long? ProductId { get; private set; }
    /// <summary>数量。</summary>
    public decimal Qty { get; private set; }
    /// <summary>Received数量。</summary>
    public decimal ReceivedQty { get; private set; }
    /// <summary>计量单位 Id。</summary>
    public long UomId { get; private set; }
    /// <summary>Unit Price。</summary>
    public decimal? UnitPrice { get; private set; }
    /// <summary>Idempotency Key。</summary>
    public string? IdempotencyKey { get; private set; }
    /// <summary>备注。</summary>
    public string Remark { get; private set; } = string.Empty;
    /// <summary>软删除。</summary>
    public bool IsDeleted { get; set; }

    internal static PurchaseOrderLine Create(
        long lineId,
        long purchaseOrderId,
        int lineNo,
        int lineType,
        long? materialId,
        long? productId,
        decimal qty,
        long uomId,
        decimal? unitPrice,
        string remark,
        string? idempotencyKey) =>
        new()
        {
            Id = lineId,
            PurchaseOrderId = purchaseOrderId,
            LineNo = lineNo,
            LineType = lineType,
            MaterialId = materialId,
            ProductId = productId,
            Qty = qty,
            UomId = uomId,
            UnitPrice = unitPrice,
            Remark = remark,
            IdempotencyKey = idempotencyKey,
        };

    internal void RecordReceipt(decimal qty)
    {
        if (qty <= 0)
        {
            throw new PurchaseOrderDomainException("收货数量必须大于 0");
        }

        if (ReceivedQty + qty > Qty)
        {
            throw new PurchaseOrderDomainException("收货数量不能超过订购数量");
        }

        ReceivedQty += qty;
    }
}
