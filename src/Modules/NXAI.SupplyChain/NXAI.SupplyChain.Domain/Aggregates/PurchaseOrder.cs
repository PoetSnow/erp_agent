using NXAI.Infra.IdGenerater.Yitter;
using NXAI.Infra.Repository;
using NXAI.Shared.Domain.Entities;
using NXAI.SupplyChain.Domain.Exceptions;
using NXAI.SupplyChain.Domain.Models;

namespace NXAI.SupplyChain.Domain.Aggregates;

/// <summary>
/// 采购订单聚合根（同时作为 EF 实体持久化，无 Domain↔EF 双份映射）。
/// </summary>
public class PurchaseOrder : AggregateRootWithFullAuditInfo
{
    public const int DraftStatus = 1;
    public const int ConfirmedStatus = 2;
    public const int PartialReceivedStatus = 3;
    public const int CompletedStatus = 4;
    public const int CancelledStatus = 5;
    public const int CategoryMaterial = 1;
    public const int CategoryProduct = 2;
    public const int CategoryMixed = 3;

    /// <summary>Order号最大长度。</summary>
    public static readonly int OrderNo_MaxLength = 32;
    /// <summary>Idempotency Key最大长度。</summary>
    public static readonly int IdempotencyKey_MaxLength = 64;
    /// <summary>备注最大长度。</summary>
    public static readonly int Remark_MaxLength = 512;

    private PurchaseOrder()
    {
    }

    internal PurchaseOrder(
        long id,
        string orderNo,
        long supplierId,
        int purchaseCategory,
        DateTime orderDate,
        DateTime? expectedDate,
        string remark,
        string idempotencyKey)
    {
        if (id <= 0)
        {
            throw new PurchaseOrderDomainException("采购单 Id 无效");
        }

        Id = id;
        OrderNo = orderNo;
        SupplierId = supplierId;
        PurchaseCategory = purchaseCategory;
        OrderDate = orderDate;
        ExpectedDate = expectedDate;
        Status = DraftStatus;
        Remark = remark ?? string.Empty;
        IdempotencyKey = idempotencyKey.Trim();
    }

    /// <summary>Order号。</summary>
    public string OrderNo { get; private set; } = string.Empty;
    /// <summary>供应商 Id。</summary>
    public long SupplierId { get; private set; }
    /// <summary>Purchase Category。</summary>
    public int PurchaseCategory { get; private set; }
    /// <summary>Order日期。</summary>
    public DateTime OrderDate { get; private set; }
    /// <summary>Expected日期。</summary>
    public DateTime? ExpectedDate { get; private set; }
    /// <summary>状态。</summary>
    public int Status { get; private set; }
    /// <summary>Total Amount。</summary>
    public decimal? TotalAmount { get; private set; }
    /// <summary>Idempotency Key。</summary>
    public string IdempotencyKey { get; private set; } = string.Empty;
    /// <summary>备注。</summary>
    public string Remark { get; private set; } = string.Empty;
    /// <summary>软删除。</summary>
    public bool IsDeleted { get; set; }

    /// <summary>Lines。</summary>
    public ICollection<PurchaseOrderLine> Lines { get; } = [];

    /// <summary>
    /// 创建采购单聚合（含明细）。
    /// </summary>
    public static PurchaseOrder Create(PurchaseOrderCreationCommand command, string orderNo)
    {
        command.EnsureValid();

        var order = new PurchaseOrder(
            IdGenerater.GetNextId(),
            orderNo,
            command.SupplierId,
            command.PurchaseCategory,
            DateTime.Now,
            command.ExpectedDate,
            command.Remark,
            command.IdempotencyKey);

        foreach (var lineCommand in command.Lines)
        {
            order.AddLine(lineCommand);
        }

        order.EnsureHasActiveLines();
        return order;
    }

    /// <summary>
    /// 追加明细；行级幂等键重复时返回已有行。
    /// </summary>
    public PurchaseOrderLine AddLine(PurchaseOrderLineCommand command) =>
        AddLine(command, IdGenerater.GetNextId());

    /// <summary>
    /// 追加明细；行级幂等键重复时返回已有行。
    /// </summary>
    public PurchaseOrderLine AddLine(PurchaseOrderLineCommand command, long lineId)
    {
        EnsureDraft();
        command.EnsureValid();

        if (lineId <= 0)
        {
            throw new PurchaseOrderDomainException("明细 Id 无效");
        }

        if (!string.IsNullOrWhiteSpace(command.IdempotencyKey))
        {
            var existing = ActiveLines.FirstOrDefault(x => x.IdempotencyKey == command.IdempotencyKey);
            if (existing is not null)
            {
                return existing;
            }
        }

        if (command.LineType == PurchaseOrderLine.LineTypeMaterial)
        {
            if (ActiveLines.Any(x => x.LineType == PurchaseOrderLine.LineTypeMaterial && x.MaterialId == command.MaterialId))
            {
                throw new PurchaseOrderDomainException("同一采购单不可重复添加相同物料");
            }
        }
        else if (command.LineType == PurchaseOrderLine.LineTypeProduct)
        {
            if (ActiveLines.Any(x => x.LineType == PurchaseOrderLine.LineTypeProduct && x.ProductId == command.ProductId))
            {
                throw new PurchaseOrderDomainException("同一采购单不可重复添加相同产品");
            }
        }

        var line = PurchaseOrderLine.Create(
            lineId,
            Id,
            NextLineNo(),
            command.LineType,
            command.MaterialId,
            command.ProductId,
            command.Qty,
            command.UomId,
            command.UnitPrice,
            command.Remark ?? string.Empty,
            string.IsNullOrWhiteSpace(command.IdempotencyKey) ? null : command.IdempotencyKey.Trim());

        Lines.Add(line);
        RecalculateTotal();
        return line;
    }

    public void RemoveLine(long lineId)
    {
        EnsureDraft();

        var line = ActiveLines.FirstOrDefault(x => x.Id == lineId)
            ?? throw new PurchaseOrderDomainException("采购明细不存在");

        if (line.ReceivedQty > 0)
        {
            throw new PurchaseOrderDomainException("已有入库记录的明细不可删除");
        }

        Lines.Remove(line);
        RecalculateTotal();
    }

    public void Confirm()
    {
        if (Status != DraftStatus)
        {
            throw new PurchaseOrderDomainException("仅草稿状态的采购单可确认");
        }

        EnsureHasActiveLines();
        Status = ConfirmedStatus;
    }

    /// <summary>
    /// 作废采购单（草稿，或已确认但尚未收货）。
    /// </summary>
    public void Cancel()
    {
        if (Status == CancelledStatus)
        {
            throw new PurchaseOrderDomainException("采购单已作废");
        }

        if (Status is PartialReceivedStatus or CompletedStatus)
        {
            throw new PurchaseOrderDomainException("已有到货记录的采购单不可作废");
        }

        if (Status == ConfirmedStatus && ActiveLines.Any(x => x.ReceivedQty > 0))
        {
            throw new PurchaseOrderDomainException("已有收货记录的采购单不可作废");
        }

        if (Status is not DraftStatus and not ConfirmedStatus)
        {
            throw new PurchaseOrderDomainException("当前状态不可作废");
        }

        Status = CancelledStatus;
    }

    /// <summary>
    /// 记录采购入库收货数量（物料行或成品行）。
    /// </summary>
    public void RecordReceipt(long lineId, decimal qty)
    {
        EnsureReceivable();

        var line = ActiveLines.FirstOrDefault(x => x.Id == lineId)
            ?? throw new PurchaseOrderDomainException("采购明细不存在");

        line.RecordReceipt(qty);
        RefreshReceiptStatus();
    }

    public void RefreshReceiptStatus()
    {
        var lines = ActiveLines.ToList();
        if (lines.Count == 0)
        {
            return;
        }

        Status = lines.All(x => x.ReceivedQty >= x.Qty)
            ? CompletedStatus
            : lines.Any(x => x.ReceivedQty > 0)
                ? PartialReceivedStatus
                : ConfirmedStatus;
    }

    private void EnsureReceivable()
    {
        if (Status != ConfirmedStatus && Status != PartialReceivedStatus)
        {
            throw new PurchaseOrderDomainException("仅已确认或部分到货的采购单可收货");
        }
    }

    public void RecalculateTotal()
    {
        var lines = ActiveLines.ToList();
        TotalAmount = lines.Count > 0 && lines.All(x => x.UnitPrice.HasValue)
            ? lines.Sum(x => x.UnitPrice!.Value * x.Qty)
            : null;
    }

    public void EnsureHasActiveLines()
    {
        if (!ActiveLines.Any())
        {
            throw new PurchaseOrderDomainException("采购明细不能为空");
        }
    }

    private void EnsureDraft()
    {
        if (Status != DraftStatus)
        {
            throw new PurchaseOrderDomainException("仅草稿状态的采购单可维护明细");
        }
    }

    private int NextLineNo() => ActiveLines.Any() ? ActiveLines.Max(x => x.LineNo) + 1 : 1;

    private IEnumerable<PurchaseOrderLine> ActiveLines => Lines.Where(x => !x.IsDeleted);
}
