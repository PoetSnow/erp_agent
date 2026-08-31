using NXAI.Infra.IdGenerater.Yitter;
using NXAI.Infra.Repository;
using NXAI.SupplyChain.Domain.Constants;
using NXAI.SupplyChain.Domain.Exceptions;
using NXAI.SupplyChain.Domain.Models;
using NXAI.SupplyChain.Domain.Rules;

namespace NXAI.SupplyChain.Domain.Aggregates;

/// <summary>
/// 采购退货单
/// </summary>
public class PurchaseReturn : EfFullAuditEntity, ISoftDelete
{
    public const int StatusDraft = 1;
    public const int StatusPosted = 2;
    public const int TransactionTypeOut = 2;

    /// <summary>退料单号最大长度。</summary>
    public static readonly int ReturnNo_MaxLength = 32;
    /// <summary>备注最大长度。</summary>
    public static readonly int Remark_MaxLength = 512;

    /// <summary>退料单号。</summary>
    public string ReturnNo { get; set; } = string.Empty;
    /// <summary>Purchase Order Id。</summary>
    public long PurchaseOrderId { get; set; }
    /// <summary>供应商 Id。</summary>
    public long SupplierId { get; set; }
    /// <summary>仓库 Id。</summary>
    public long WarehouseId { get; set; }
    /// <summary>状态。</summary>
    public int Status { get; set; }
    /// <summary>Return日期。</summary>
    public DateTime ReturnDate { get; set; }
    /// <summary>过账时间。</summary>
    public DateTime? PostedTime { get; set; }
    /// <summary>备注。</summary>
    public string Remark { get; set; } = string.Empty;
    /// <summary>软删除。</summary>
    public bool IsDeleted { get; set; }

    /// <summary>Lines。</summary>
    public ICollection<PurchaseReturnLine> Lines { get; } = [];
    /// <summary>Serials。</summary>
    public ICollection<PurchaseReturnSerial> Serials { get; } = [];

    public static PurchaseReturn Create(
        PurchaseReturnCreationCommand command,
        PurchaseOrder order,
        string returnNo)
    {
        command.EnsureValid();

        var returnDate = command.ReturnDate ?? DateTime.Now;
        var purchaseReturn = new PurchaseReturn
        {
            Id = IdGenerater.GetNextId(),
            ReturnNo = returnNo,
            PurchaseOrderId = order.Id,
            SupplierId = order.SupplierId,
            WarehouseId = command.WarehouseId,
            Status = StatusDraft,
            ReturnDate = returnDate,
            Remark = command.Remark ?? string.Empty,
        };

        var lineNo = 1;
        foreach (var lineCommand in command.Lines)
        {
            var poLine = order.Lines.FirstOrDefault(x => x.Id == lineCommand.PurchaseOrderLineId && !x.IsDeleted)
                ?? throw new PurchaseReturnDomainException("采购明细不存在");

            if (lineCommand.Qty > poLine.ReceivedQty)
            {
                throw new PurchaseReturnDomainException("退货数量超过已收数量");
            }

            var isSerialManaged = poLine.MaterialId.HasValue
                && command.MaterialLabels.GetValueOrDefault(poLine.MaterialId.Value)?.IsSerialManaged == true;
            if (isSerialManaged)
            {
                SerialNumberRules.EnsureQtyMatches(lineCommand.SerialNos, lineCommand.Qty);
            }

            var line = new PurchaseReturnLine
            {
                Id = IdGenerater.GetNextId(),
                PurchaseReturnId = purchaseReturn.Id,
                LineNo = lineNo++,
                PurchaseOrderLineId = poLine.Id,
                MaterialId = poLine.MaterialId,
                ProductId = poLine.ProductId,
                Qty = lineCommand.Qty,
                UomId = poLine.UomId,
                Remark = lineCommand.Remark ?? string.Empty,
            };
            purchaseReturn.Lines.Add(line);

            if (poLine.MaterialId.HasValue)
            {
                foreach (var serialNo in lineCommand.SerialNos.Select(x => x.Trim()))
                {
                    purchaseReturn.Serials.Add(new PurchaseReturnSerial
                    {
                        Id = IdGenerater.GetNextId(),
                        PurchaseReturnId = purchaseReturn.Id,
                        PurchaseReturnLineId = line.Id,
                        MaterialId = poLine.MaterialId.Value,
                        SerialNo = serialNo,
                    });
                }
            }
        }

        return purchaseReturn;
    }

    public PurchaseReturnPostPlan Post(IReadOnlyList<PurchaseReturnSerial> serials)
    {
        if (Status != StatusDraft)
        {
            throw new PurchaseReturnDomainException("仅草稿状态的退货单可过账");
        }

        var now = DateTime.Now;
        var ledgerLines = new List<InventoryLedgerLineCommand>();
        var removedSerials = new List<RemoveMaterialSerialForReturnCommand>();

        foreach (var line in Lines.Where(x => !x.IsDeleted).OrderBy(x => x.LineNo))
        {
            if (line.MaterialId.HasValue)
            {
                var lineSerials = serials
                    .Where(x => x.PurchaseReturnLineId == line.Id)
                    .Select(x => x.SerialNo)
                    .ToList();
                if (lineSerials.Count > 0)
                {
                    removedSerials.Add(new RemoveMaterialSerialForReturnCommand
                    {
                        MaterialId = line.MaterialId.Value,
                        SerialNos = lineSerials,
                    });
                }

                ledgerLines.Add(new InventoryLedgerLineCommand
                {
                    WarehouseId = WarehouseId,
                    MaterialId = line.MaterialId,
                    Qty = line.Qty,
                    TransactionType = TransactionTypeOut,
                    BizType = (int)StockBizType.PurchaseReturn,
                    BizDocId = Id,
                    BizDocLineId = line.Id,
                    TransactionNo = $"{ReturnNo}-{line.LineNo:0000}",
                });
            }
        }

        Status = StatusPosted;
        PostedTime = now;

        return new PurchaseReturnPostPlan
        {
            PostedTime = now,
            LedgerLines = ledgerLines,
            RemovedSerials = removedSerials,
        };
    }
}
