using NXAI.Infra.IdGenerater.Yitter;
using NXAI.Infra.Repository;
using NXAI.SupplyChain.Domain.Constants;
using NXAI.SupplyChain.Domain.Entities;
using NXAI.SupplyChain.Domain.Exceptions;
using NXAI.SupplyChain.Domain.Models;
using NXAI.SupplyChain.Domain.Rules;

namespace NXAI.SupplyChain.Domain.Aggregates;

/// <summary>
/// 出库单聚合根。
/// </summary>
public class StockOutbound : EfFullAuditEntity, ISoftDelete
{
    public const int OutboundTypeSales = 1;
    public const int StatusDraft = 1;
    public const int StatusPosted = 2;
    public const int StatusVoided = 3;
    public const int TransactionTypeOut = 2;

    /// <summary>Outbound号最大长度。</summary>
    public static readonly int OutboundNo_MaxLength = 32;
    /// <summary>备注最大长度。</summary>
    public static readonly int Remark_MaxLength = 512;
    /// <summary>Sales Order号最大长度。</summary>
    public static readonly int SalesOrderNo_MaxLength = 32;
    /// <summary>Channel Source最大长度。</summary>
    public static readonly int ChannelSource_MaxLength = 64;
    /// <summary>External Order号最大长度。</summary>
    public static readonly int ExternalOrderNo_MaxLength = 64;
    /// <summary>Consignee Name最大长度。</summary>
    public static readonly int ConsigneeName_MaxLength = 64;
    /// <summary>Consignee Mobile最大长度。</summary>
    public static readonly int ConsigneeMobile_MaxLength = 20;
    /// <summary>Consignee Region Code最大长度。</summary>
    public static readonly int ConsigneeRegionCode_MaxLength = 12;
    /// <summary>Consignee Address最大长度。</summary>
    public static readonly int ConsigneeAddress_MaxLength = 256;

    /// <summary>Outbound号。</summary>
    public string OutboundNo { get; set; } = string.Empty;
    /// <summary>Outbound类型。</summary>
    public int OutboundType { get; set; }
    /// <summary>状态。</summary>
    public int Status { get; set; }
    /// <summary>仓库 Id。</summary>
    public long WarehouseId { get; set; }
    /// <summary>Sales Order Id。</summary>
    public long? SalesOrderId { get; set; }
    /// <summary>商业客户 Id（→ md_customer，来自销售单快照）。</summary>
    public long? CustomerId { get; set; }
    /// <summary>Sales Order号。</summary>
    public string SalesOrderNo { get; set; } = string.Empty;
    /// <summary>Channel类型。</summary>
    public int ChannelType { get; set; }
    /// <summary>Channel Source。</summary>
    public string ChannelSource { get; set; } = string.Empty;
    /// <summary>External Order号。</summary>
    public string ExternalOrderNo { get; set; } = string.Empty;
    /// <summary>Delivery Mode。</summary>
    public int DeliveryMode { get; set; }
    /// <summary>Consignee Name。</summary>
    public string ConsigneeName { get; set; } = string.Empty;
    /// <summary>Consignee Mobile。</summary>
    public string ConsigneeMobile { get; set; } = string.Empty;
    /// <summary>Consignee Region Code。</summary>
    public string ConsigneeRegionCode { get; set; } = string.Empty;
    /// <summary>Consignee Address。</summary>
    public string ConsigneeAddress { get; set; } = string.Empty;
    /// <summary>Outbound日期。</summary>
    public DateTime OutboundDate { get; set; }
    /// <summary>过账时间。</summary>
    public DateTime? PostedTime { get; set; }
    /// <summary>备注。</summary>
    public string Remark { get; set; } = string.Empty;
    /// <summary>软删除。</summary>
    public bool IsDeleted { get; set; }

    /// <summary>Lines。</summary>
    public ICollection<StockOutboundLine> Lines { get; } = [];
    /// <summary>Serials。</summary>
    public ICollection<StockOutboundSerial> Serials { get; } = [];

    public static StockOutbound CreateSales(
        SalesOutboundCreationCommand command,
        string outboundNo,
        IReadOnlyDictionary<(long ProductId, string SerialNo), long?> inventorySerialIds)
    {
        command.EnsureValid();
        var salesOrder = command.SalesOrder
            ?? throw new StockOutboundDomainException("销售订单快照未提供");

        var outboundDate = command.OutboundDate ?? DateTime.Now;
        var outbound = new StockOutbound
        {
            Id = IdGenerater.GetNextId(),
            OutboundNo = outboundNo,
            OutboundType = OutboundTypeSales,
            Status = StatusDraft,
            WarehouseId = command.WarehouseId,
            SalesOrderId = salesOrder.Id,
            CustomerId = salesOrder.CustomerId,
            SalesOrderNo = salesOrder.OrderNo,
            ChannelType = salesOrder.ChannelType,
            ChannelSource = salesOrder.ChannelSource,
            ExternalOrderNo = salesOrder.ExternalOrderNo,
            DeliveryMode = salesOrder.DeliveryMode,
            ConsigneeName = salesOrder.ConsigneeName,
            ConsigneeMobile = salesOrder.ConsigneeMobile,
            ConsigneeRegionCode = salesOrder.ConsigneeRegionCode,
            ConsigneeAddress = salesOrder.ConsigneeAddress,
            OutboundDate = outboundDate,
            Remark = command.Remark ?? string.Empty,
        };

        var lineNo = 1;
        foreach (var lineCommand in command.Lines)
        {
            var soLine = salesOrder.Lines.FirstOrDefault(x => x.Id == lineCommand.SalesOrderLineId)
                ?? throw new StockOutboundDomainException("销售明细不存在");

            if (soLine.ShippedQty + lineCommand.Qty > soLine.Qty)
            {
                throw new StockOutboundDomainException("出库数量超过销售未发数量");
            }

            var isSerialManaged = soLine.IsSerialManaged
                || command.ProductLabels.GetValueOrDefault(lineCommand.ProductId)?.IsSerialManaged == true;

            if (isSerialManaged)
            {
                if (lineCommand.Qty != Math.Floor(lineCommand.Qty))
                {
                    throw new StockOutboundDomainException("序列号管理产品出库数量须为整数");
                }

                SerialNumberRules.EnsureQtyMatches(lineCommand.ProductSerialNos, lineCommand.Qty);
            }
            else if (lineCommand.ProductSerialNos.Count > 0)
            {
                throw new StockOutboundDomainException("该产品无需录入序列号");
            }

            var line = new StockOutboundLine
            {
                Id = IdGenerater.GetNextId(),
                StockOutboundId = outbound.Id,
                LineNo = lineNo++,
                SalesOrderLineId = soLine.Id,
                SalesOrderKitId = soLine.SalesOrderKitId,
                SalesKitBomCode = soLine.SalesKitBomCode,
                SalesKitBomName = soLine.SalesKitBomName,
                KitQty = soLine.KitQty,
                ProductId = lineCommand.ProductId,
                ProductCode = soLine.ProductCode,
                ProductName = soLine.ProductName,
                Qty = lineCommand.Qty,
                UomId = lineCommand.UomId,
                UomSymbol = soLine.UomSymbol,
                IsSerialManaged = isSerialManaged,
                Remark = lineCommand.Remark ?? string.Empty,
            };
            outbound.Lines.Add(line);

            foreach (var serialNo in lineCommand.ProductSerialNos.Select(x => x.Trim()))
            {
                inventorySerialIds.TryGetValue((lineCommand.ProductId, serialNo), out var inventorySerialId);
                outbound.Serials.Add(new StockOutboundSerial
                {
                    Id = IdGenerater.GetNextId(),
                    StockOutboundId = outbound.Id,
                    StockOutboundLineId = line.Id,
                    ProductId = lineCommand.ProductId,
                    SerialNo = serialNo,
                    InventorySerialId = inventorySerialId,
                });
            }
        }

        return outbound;
    }

    public StockOutboundPostPlan Post(IReadOnlyList<StockOutboundSerial> serials)
    {
        if (Status != StatusDraft)
        {
            throw new StockOutboundDomainException("仅草稿状态的出库单可过账");
        }

        var now = DateTime.Now;
        var ledgerLines = new List<InventoryLedgerLineCommand>();
        var soldSerials = new List<MarkProductSoldCommand>();

        foreach (var line in Lines.Where(x => !x.IsDeleted).OrderBy(x => x.LineNo))
        {
            var lineSerials = serials
                .Where(x => x.StockOutboundLineId == line.Id)
                .Select(x => x.SerialNo)
                .ToList();

            if (lineSerials.Count > 0)
            {
                soldSerials.Add(new MarkProductSoldCommand
                {
                    ProductId = line.ProductId,
                    SerialNos = lineSerials,
                });
            }

            ledgerLines.Add(new InventoryLedgerLineCommand
            {
                WarehouseId = WarehouseId,
                ProductId = line.ProductId,
                Qty = line.Qty,
                TransactionType = TransactionTypeOut,
                BizType = (int)StockBizType.SalesOutbound,
                BizDocId = Id,
                BizDocLineId = line.Id,
                TransactionNo = $"{OutboundNo}-{line.LineNo:0000}",
                ItemLabel = FormatProductLabel(line.ProductCode, line.ProductName),
            });
        }

        Status = StatusPosted;
        PostedTime = now;

        return new StockOutboundPostPlan
        {
            PostedTime = now,
            LedgerLines = ledgerLines,
            SoldSerials = soldSerials,
        };
    }

    public void Void()
    {
        if (Status != StatusDraft)
        {
            throw new StockOutboundDomainException("仅草稿状态的出库单可作废");
        }

        Status = StatusVoided;
    }

    private static string FormatProductLabel(string productCode, string productName)
    {
        var code = productCode.Trim();
        var name = productName.Trim();
        if (code.Length == 0)
        {
            return name;
        }

        if (name.Length == 0 || string.Equals(code, name, StringComparison.OrdinalIgnoreCase))
        {
            return code;
        }

        return $"{code} {name}";
    }
}
