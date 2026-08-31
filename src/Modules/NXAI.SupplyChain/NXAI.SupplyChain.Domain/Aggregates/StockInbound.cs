using NXAI.Infra.IdGenerater.Yitter;
using NXAI.Infra.Repository;
using NXAI.SupplyChain.Domain.Constants;
using NXAI.SupplyChain.Domain.Entities;
using NXAI.SupplyChain.Domain.Exceptions;
using NXAI.SupplyChain.Domain.Models;
using NXAI.SupplyChain.Domain.Rules;

namespace NXAI.SupplyChain.Domain.Aggregates;

/// <summary>
/// 入库单聚合根（采购入库 / 生产入库）。
/// </summary>
public class StockInbound : EfFullAuditEntity, ISoftDelete
{
    public const int InboundTypePurchase = 1;
    public const int InboundTypeProduction = 2;
    public const int StatusDraft = 1;
    public const int StatusPosted = 2;
    public const int TransactionTypeIn = 1;

    /// <summary>Inbound号最大长度。</summary>
    public static readonly int InboundNo_MaxLength = 32;
    /// <summary>备注最大长度。</summary>
    public static readonly int Remark_MaxLength = 512;

    /// <summary>Inbound号。</summary>
    public string InboundNo { get; set; } = string.Empty;
    /// <summary>Inbound类型。</summary>
    public int InboundType { get; set; }
    /// <summary>状态。</summary>
    public int Status { get; set; }
    /// <summary>仓库 Id。</summary>
    public long WarehouseId { get; set; }
    /// <summary>供应商 Id。</summary>
    public long? SupplierId { get; set; }
    /// <summary>Purchase Order Id。</summary>
    public long? PurchaseOrderId { get; set; }
    /// <summary>生产工单 Id。</summary>
    public long? WorkOrderId { get; set; }
    /// <summary>Inbound日期。</summary>
    public DateTime InboundDate { get; set; }
    /// <summary>过账时间。</summary>
    public DateTime? PostedTime { get; set; }
    /// <summary>备注。</summary>
    public string Remark { get; set; } = string.Empty;
    /// <summary>软删除。</summary>
    public bool IsDeleted { get; set; }

    /// <summary>Lines。</summary>
    public ICollection<StockInboundLine> Lines { get; } = [];

    public static StockInboundDraftResult CreatePurchase(
        PurchaseInboundCreationCommand command,
        PurchaseOrder order,
        string inboundNo,
        IReadOnlyDictionary<long, decimal> pendingByPoLine)
    {
        command.EnsureValid();

        if (order.Status != PurchaseOrder.ConfirmedStatus && order.Status != PurchaseOrder.PartialReceivedStatus)
        {
            throw new StockInboundDomainException("仅已确认或部分到货的采购单可创建入库单");
        }

        var inboundDate = command.InboundDate ?? DateTime.Now;
        var inbound = new StockInbound
        {
            Id = IdGenerater.GetNextId(),
            InboundNo = inboundNo,
            InboundType = InboundTypePurchase,
            Status = StatusDraft,
            WarehouseId = command.WarehouseId,
            SupplierId = order.SupplierId,
            PurchaseOrderId = order.Id,
            InboundDate = inboundDate,
            Remark = command.Remark ?? string.Empty,
        };

        var draftSerials = new List<StockInboundSerial>();
        var lineNo = 1;

        foreach (var lineCommand in command.Lines)
        {
            var poLine = order.Lines.FirstOrDefault(x => x.Id == lineCommand.PurchaseOrderLineId && !x.IsDeleted)
                ?? throw new StockInboundDomainException("采购明细不存在");

            EnsureRemainingQty(poLine, lineCommand.Qty, pendingByPoLine);

            StockInboundLine inboundLine;
            if (poLine.LineType == PurchaseOrderLine.LineTypeMaterial)
            {
                if (!poLine.MaterialId.HasValue)
                {
                    throw new StockInboundDomainException("采购物料行缺少物料");
                }

                var isSerialManaged = command.MaterialLabels.GetValueOrDefault(poLine.MaterialId.Value)?.IsSerialManaged == true;
                if (isSerialManaged)
                {
                    SerialNumberRules.EnsureRequiredForManagedItem(lineCommand.SerialNos, lineCommand.Qty, "序列号管理物料");
                }
                else
                {
                    SerialNumberRules.EnsureNoSerialsForNonManagedItem(lineCommand.SerialNos, "非序列号管理物料");
                }

                inboundLine = CreateLine(inbound.Id, lineNo++, StockInboundLine.LineTypeMaterial, poLine, lineCommand);
                draftSerials.AddRange(CreateDraftSerials(
                    inbound.Id,
                    command.WarehouseId,
                    materialId: poLine.MaterialId.Value,
                    productId: null,
                    lineCommand.SerialNos));
            }
            else if (poLine.LineType == PurchaseOrderLine.LineTypeProduct)
            {
                if (!poLine.ProductId.HasValue)
                {
                    throw new StockInboundDomainException("采购成品行缺少产品");
                }

                var isProductSerialManaged = command.ProductLabels.GetValueOrDefault(poLine.ProductId.Value)?.IsSerialManaged == true;
                if (isProductSerialManaged)
                {
                    SerialNumberRules.EnsureRequiredForManagedItem(lineCommand.SerialNos, lineCommand.Qty, "序列号管理成品");
                }
                else
                {
                    SerialNumberRules.EnsureNoSerialsForNonManagedItem(lineCommand.SerialNos, "非序列号管理成品");
                }

                inboundLine = CreateLine(inbound.Id, lineNo++, StockInboundLine.LineTypeProduct, poLine, lineCommand);
                draftSerials.AddRange(CreateDraftSerials(
                    inbound.Id,
                    command.WarehouseId,
                    materialId: null,
                    productId: poLine.ProductId.Value,
                    lineCommand.SerialNos));
            }
            else
            {
                throw new StockInboundDomainException("不支持的采购行类型");
            }

            inbound.Lines.Add(inboundLine);
        }

        return new StockInboundDraftResult { Inbound = inbound, DraftSerials = draftSerials };
    }

    public static StockInbound CreateProduction(ProductionInboundCreationCommand command, string inboundNo)
    {
        command.EnsureValid();

        if (command.ProductSerialNos.Count > 0)
        {
            SerialNumberRules.EnsureQtyMatches(command.ProductSerialNos, command.Qty);
        }

        var inboundDate = command.InboundDate ?? DateTime.Now;
        var inbound = new StockInbound
        {
            Id = IdGenerater.GetNextId(),
            InboundNo = inboundNo,
            InboundType = InboundTypeProduction,
            Status = StatusDraft,
            WarehouseId = command.WarehouseId,
            WorkOrderId = command.WorkOrderId,
            InboundDate = inboundDate,
            Remark = command.Remark ?? string.Empty,
        };

        inbound.Lines.Add(new StockInboundLine
        {
            Id = IdGenerater.GetNextId(),
            StockInboundId = inbound.Id,
            LineNo = 1,
            LineType = StockInboundLine.LineTypeProduct,
            ProductId = command.ProductId,
            Qty = command.Qty,
            UomId = command.UomId,
            Remark = command.Remark ?? string.Empty,
        });

        return inbound;
    }

    public StockInboundPostPlan PostPurchase(
        PurchaseOrder order,
        IReadOnlyDictionary<long, decimal> pendingByPoLine,
        IReadOnlyDictionary<long, MaterialRef> materialLabels,
        IReadOnlyDictionary<long, ProductRef> productLabels,
        IReadOnlyList<StockInboundSerial> serials)
    {
        EnsureDraftForPosting();

        if (InboundType != InboundTypePurchase || !PurchaseOrderId.HasValue)
        {
            throw new StockInboundDomainException("非采购入库单");
        }

        var now = DateTime.Now;
        var ledgerLines = new List<InventoryLedgerLineCommand>();
        var materialSerials = new List<RegisterMaterialSerialFromInboundCommand>();
        var productSerials = new List<RegisterProductSerialFromInboundCommand>();

        foreach (var line in Lines.OrderBy(x => x.LineNo))
        {
            var poLine = order.Lines.FirstOrDefault(x => x.Id == line.SourcePurchaseOrderLineId && !x.IsDeleted)
                ?? throw new StockInboundDomainException("采购明细不存在");

            EnsureRemainingQty(poLine, line.Qty, pendingByPoLine);

            if (poLine.LineType == PurchaseOrderLine.LineTypeMaterial
                && poLine.MaterialId.HasValue
                && materialLabels.GetValueOrDefault(poLine.MaterialId.Value)?.IsSerialManaged == true)
            {
                var lineSerials = serials
                    .Where(x => x.MaterialId == poLine.MaterialId.Value)
                    .Select(x => x.SerialNo)
                    .ToList();
                SerialNumberRules.EnsureQtyMatches(lineSerials, line.Qty);
            }
            else if (poLine.LineType == PurchaseOrderLine.LineTypeProduct
                && poLine.ProductId.HasValue
                && productLabels.GetValueOrDefault(poLine.ProductId.Value)?.IsSerialManaged == true)
            {
                var lineSerials = serials
                    .Where(x => x.ProductId == poLine.ProductId.Value)
                    .Select(x => x.SerialNo)
                    .ToList();
                SerialNumberRules.EnsureQtyMatches(lineSerials, line.Qty);
            }

            order.RecordReceipt(line.SourcePurchaseOrderLineId!.Value, line.Qty);

            ledgerLines.Add(BuildLedgerLine(line, (int)StockBizType.PurchaseInbound, now));

            if (line.MaterialId.HasValue)
            {
                var lineSerials = serials
                    .Where(x => x.MaterialId == line.MaterialId.Value)
                    .Select(x => x.SerialNo)
                    .ToList();
                if (lineSerials.Count > 0)
                {
                    materialSerials.Add(new RegisterMaterialSerialFromInboundCommand
                    {
                        StockInboundId = Id,
                        WarehouseId = WarehouseId,
                        MaterialId = line.MaterialId.Value,
                        SerialNos = lineSerials,
                    });
                }
            }
            else if (line.ProductId.HasValue)
            {
                var lineSerials = serials
                    .Where(x => x.ProductId == line.ProductId.Value)
                    .Select(x => x.SerialNo)
                    .ToList();
                if (lineSerials.Count > 0)
                {
                    productSerials.Add(new RegisterProductSerialFromInboundCommand
                    {
                        StockInboundId = Id,
                        WarehouseId = WarehouseId,
                        ProductId = line.ProductId.Value,
                        SerialNos = lineSerials,
                    });
                }
            }
        }

        Status = StatusPosted;
        PostedTime = now;

        return new StockInboundPostPlan
        {
            PostedTime = now,
            LedgerLines = ledgerLines,
            MaterialSerials = materialSerials,
            ProductSerials = productSerials,
        };
    }

    public StockInboundPostPlan PostProduction(IReadOnlyList<string> productSerialNos)
    {
        EnsureDraftForPosting();

        if (InboundType != InboundTypeProduction)
        {
            throw new StockInboundDomainException("非生产入库单");
        }

        if (!WorkOrderId.HasValue)
        {
            throw new StockInboundDomainException("生产入库单缺少工单关联");
        }

        if (productSerialNos.Count > 0)
        {
            SerialNumberRules.EnsureQtyMatches(productSerialNos, Lines.Sum(x => x.Qty));
        }

        var now = DateTime.Now;
        var ledgerLines = new List<InventoryLedgerLineCommand>();
        var productSerials = new List<RegisterProductSerialFromInboundCommand>();

        foreach (var line in Lines.OrderBy(x => x.LineNo))
        {
            ledgerLines.Add(BuildLedgerLine(line, (int)StockBizType.ProductionInbound, now));

            if (line.ProductId.HasValue && productSerialNos.Count > 0)
            {
                productSerials.Add(new RegisterProductSerialFromInboundCommand
                {
                    StockInboundId = Id,
                    WarehouseId = WarehouseId,
                    ProductId = line.ProductId.Value,
                    WorkOrderId = WorkOrderId,
                    SerialNos = productSerialNos,
                });
            }
        }

        Status = StatusPosted;
        PostedTime = now;

        return new StockInboundPostPlan
        {
            PostedTime = now,
            LedgerLines = ledgerLines,
            ProductSerials = productSerials,
        };
    }

    private void EnsureDraftForPosting()
    {
        if (Status != StatusDraft)
        {
            throw new StockInboundDomainException("仅草稿状态的入库单可过账");
        }

        if (Lines.Count == 0)
        {
            throw new StockInboundDomainException("入库明细不能为空");
        }
    }

    private InventoryLedgerLineCommand BuildLedgerLine(StockInboundLine line, int bizType, DateTime transactionTime) =>
        new()
        {
            WarehouseId = WarehouseId,
            MaterialId = line.MaterialId,
            ProductId = line.ProductId,
            Qty = line.Qty,
            TransactionType = TransactionTypeIn,
            BizType = bizType,
            BizDocId = Id,
            BizDocLineId = line.Id,
            TransactionNo = $"{InboundNo}-{line.LineNo:0000}",
            Remark = line.Remark,
        };

    private static void EnsureRemainingQty(
        PurchaseOrderLine poLine,
        decimal inboundQty,
        IReadOnlyDictionary<long, decimal> pendingByPoLine)
    {
        var pendingQty = pendingByPoLine.GetValueOrDefault(poLine.Id);
        var remaining = poLine.Qty - poLine.ReceivedQty - pendingQty;
        if (remaining <= 0)
        {
            throw new StockInboundDomainException("该采购行已无可用入库余量（含草稿占用）");
        }

        if (inboundQty > remaining)
        {
            throw new StockInboundDomainException("入库数量超过采购可收数量");
        }
    }

    private static StockInboundLine CreateLine(
        long inboundId,
        int lineNo,
        int lineType,
        PurchaseOrderLine poLine,
        PurchaseInboundLineCommand lineCommand) =>
        new()
        {
            Id = IdGenerater.GetNextId(),
            StockInboundId = inboundId,
            LineNo = lineNo,
            LineType = lineType,
            MaterialId = poLine.MaterialId,
            ProductId = poLine.ProductId,
            Qty = lineCommand.Qty,
            UomId = poLine.UomId,
            SourcePurchaseOrderLineId = poLine.Id,
            Remark = lineCommand.Remark ?? string.Empty,
        };

    private static IEnumerable<StockInboundSerial> CreateDraftSerials(
        long inboundId,
        long warehouseId,
        long? materialId,
        long? productId,
        IReadOnlyList<string> serialNos) =>
        serialNos
            .Select(x => x.Trim())
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(serialNo => new StockInboundSerial
            {
                Id = IdGenerater.GetNextId(),
                StockInboundId = inboundId,
                MaterialId = materialId,
                ProductId = productId,
                SerialNo = serialNo,
                WarehouseId = warehouseId,
            });
}
