using NXAI.Infra.IdGenerater.Yitter;
using NXAI.Infra.Repository;
using NXAI.Sales.Domain.Exceptions;
using NXAI.Sales.Domain.Models;

namespace NXAI.Sales.Domain.Aggregates;

/// <summary>
/// 销售订单
/// </summary>
public class SalesOrder : EfFullAuditEntity, ISoftDelete
{
    public const int StatusDraft = 1;
    public const int StatusConfirmed = 2;
    public const int StatusPartialShipped = 3;
    public const int StatusCompleted = 4;

    /// <summary>Order号最大长度。</summary>
    public static readonly int OrderNo_MaxLength = 32;
    /// <summary>Idempotency Key最大长度。</summary>
    public static readonly int IdempotencyKey_MaxLength = 64;
    /// <summary>备注最大长度。</summary>
    public static readonly int Remark_MaxLength = 512;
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
    /// <summary>Currency最大长度。</summary>
    public static readonly int Currency_MaxLength = 8;

    public const int DeliveryModeExpress = 1;
    public const int DeliveryModeNonExpress = 2;

    public const int ChannelTypeOffline = 1;

    /// <summary>Order号。</summary>
    public string OrderNo { get; set; } = string.Empty;
    /// <summary>Idempotency Key。</summary>
    public string IdempotencyKey { get; set; } = string.Empty;
    /// <summary>Service Region Id。</summary>
    public long ServiceRegionId { get; set; }
    /// <summary>商业客户 Id（→ md_customer）。</summary>
    public long? CustomerId { get; set; }
    /// <summary>Order日期。</summary>
    public DateTime OrderDate { get; set; }
    /// <summary>状态。</summary>
    public int Status { get; set; }
    /// <summary>Channel类型。</summary>
    public int ChannelType { get; set; }
    /// <summary>Channel Source。</summary>
    public string ChannelSource { get; set; } = string.Empty;
    /// <summary>External Order号。</summary>
    public string ExternalOrderNo { get; set; } = string.Empty;
    /// <summary>Delivery Mode。</summary>
    public int DeliveryMode { get; set; } = DeliveryModeExpress;
    /// <summary>Consignee Name。</summary>
    public string ConsigneeName { get; set; } = string.Empty;
    /// <summary>Consignee Mobile。</summary>
    public string ConsigneeMobile { get; set; } = string.Empty;
    /// <summary>Consignee Region Code。</summary>
    public string ConsigneeRegionCode { get; set; } = string.Empty;
    /// <summary>Consignee Address。</summary>
    public string ConsigneeAddress { get; set; } = string.Empty;
    /// <summary>备注。</summary>
    public string Remark { get; set; } = string.Empty;
    /// <summary>Currency。</summary>
    public string Currency { get; set; } = "CNY";
    /// <summary>Total Amount。</summary>
    public decimal TotalAmount { get; set; }
    /// <summary>软删除。</summary>
    public bool IsDeleted { get; set; }

    /// <summary>Kits。</summary>
    public ICollection<SalesOrderKit> Kits { get; } = [];
    /// <summary>Lines。</summary>
    public ICollection<SalesOrderLine> Lines { get; } = [];

    public static SalesOrder Create(SalesOrderCreationCommand command, string orderNo)
    {
        command.EnsureValid();

        var orderDate = command.OrderDate ?? DateTime.Now;
        var salesOrder = new SalesOrder
        {
            Id = IdGenerater.GetNextId(),
            OrderNo = orderNo,
            IdempotencyKey = string.IsNullOrWhiteSpace(command.IdempotencyKey)
                ? Guid.NewGuid().ToString("N")
                : command.IdempotencyKey.Trim(),
            ServiceRegionId = command.ServiceRegionId,
            CustomerId = command.CustomerId,
            OrderDate = orderDate,
            Status = StatusDraft,
            ChannelType = command.ChannelType,
            ChannelSource = command.ChannelSource ?? string.Empty,
            ExternalOrderNo = command.ExternalOrderNo ?? string.Empty,
            DeliveryMode = command.DeliveryMode,
            ConsigneeName = command.ConsigneeName?.Trim() ?? string.Empty,
            ConsigneeMobile = command.ConsigneeMobile?.Trim() ?? string.Empty,
            ConsigneeRegionCode = command.ConsigneeRegionCode?.Trim() ?? string.Empty,
            ConsigneeAddress = command.ConsigneeAddress?.Trim() ?? string.Empty,
            Currency = NormalizeCurrency(command.Currency),
            Remark = command.Remark ?? string.Empty,
        };

        salesOrder.ReplaceKitsFromResolved(command.ResolvedKits, command.LinePrices);
        salesOrder.RecalculateTotals();
        return salesOrder;
    }

    public void UpdateDraft(SalesOrderUpdateCommand command)
    {
        command.EnsureValid();
        ApplyDraftHeader(command);
        ReplaceKitsFromResolved(command.ResolvedKits, command.LinePrices);
        RecalculateTotals();
    }

    public void UpdateConfirmed(SalesOrderUpdateCommand command)
    {
        command.EnsureConfirmedValid();
        ApplyConfirmedHeader(command);
        ApplyConfirmedLinePrices(command.LinePrices);
        RecalculateTotals();
    }

    public void Confirm()
    {
        if (Status != StatusDraft)
        {
            throw new SalesOrderDomainException("仅草稿状态的销售单可确认");
        }

        if (!Lines.Any(x => !x.IsDeleted))
        {
            throw new SalesOrderDomainException("销售明细不能为空");
        }

        if (DeliveryMode == DeliveryModeExpress)
        {
            if (string.IsNullOrWhiteSpace(ConsigneeName)
                || string.IsNullOrWhiteSpace(ConsigneeMobile)
                || string.IsNullOrWhiteSpace(ConsigneeAddress))
            {
                throw new SalesOrderDomainException("走快递时须完善收货人、手机与地址");
            }
        }

        Status = StatusConfirmed;
    }

    public void RecordShipment(long salesOrderLineId, decimal qty)
    {
        var line = Lines.FirstOrDefault(x => x.Id == salesOrderLineId && !x.IsDeleted)
            ?? throw new SalesOrderDomainException("销售明细不存在");

        if (line.ShippedQty + qty > line.Qty)
        {
            throw new SalesOrderDomainException("出库数量超过销售数量");
        }

        line.ShippedQty += qty;

        var activeLines = Lines.Where(x => !x.IsDeleted).ToList();
        Status = activeLines.All(x => x.ShippedQty >= x.Qty)
            ? StatusCompleted
            : activeLines.Any(x => x.ShippedQty > 0)
                ? StatusPartialShipped
                : StatusConfirmed;
    }

    private void ApplyDraftHeader(SalesOrderUpdateCommand command)
    {
        ServiceRegionId = command.ServiceRegionId;
        CustomerId = command.CustomerId;
        ChannelType = command.ChannelType;
        ChannelSource = command.ChannelSource?.Trim() ?? string.Empty;
        ExternalOrderNo = command.ExternalOrderNo?.Trim() ?? string.Empty;
        DeliveryMode = command.DeliveryMode;
        ConsigneeName = command.ConsigneeName?.Trim() ?? string.Empty;
        ConsigneeMobile = command.ConsigneeMobile?.Trim() ?? string.Empty;
        ConsigneeRegionCode = command.ConsigneeRegionCode?.Trim() ?? string.Empty;
        ConsigneeAddress = command.ConsigneeAddress?.Trim() ?? string.Empty;
        Currency = NormalizeCurrency(command.Currency);
        Remark = command.Remark ?? string.Empty;
    }

    private void ApplyConfirmedHeader(SalesOrderUpdateCommand command)
    {
        DeliveryMode = command.DeliveryMode;
        ConsigneeName = command.ConsigneeName?.Trim() ?? string.Empty;
        ConsigneeMobile = command.ConsigneeMobile?.Trim() ?? string.Empty;
        ConsigneeRegionCode = command.ConsigneeRegionCode?.Trim() ?? string.Empty;
        ConsigneeAddress = command.ConsigneeAddress?.Trim() ?? string.Empty;
        Currency = NormalizeCurrency(command.Currency);
        Remark = command.Remark ?? string.Empty;
    }

    private void ReplaceKitsFromResolved(
        IReadOnlyList<ResolvedSalesKitContext> resolvedKits,
        IReadOnlyList<SalesOrderLinePriceCommand> linePrices)
    {
        if (Lines.Any(x => !x.IsDeleted && x.ShippedQty > 0))
        {
            throw new SalesOrderDomainException("已有出库记录的销售单不可变更套装");
        }

        var priceLookup = BuildPriceLookup(linePrices);

        foreach (var existingKit in Kits.Where(x => !x.IsDeleted))
        {
            existingKit.IsDeleted = true;
        }

        foreach (var existingLine in Lines.Where(x => !x.IsDeleted))
        {
            existingLine.IsDeleted = true;
        }

        var kitLineNo = 1;
        var orderLineNo = 1;

        foreach (var resolved in resolvedKits)
        {
            var kit = new SalesOrderKit
            {
                Id = IdGenerater.GetNextId(),
                SalesOrderId = Id,
                KitLineNo = kitLineNo++,
                SalesKitBomId = resolved.Header.Id,
                KitQty = resolved.KitQty,
                SalesKitBomCode = resolved.Header.Code,
                SalesKitBomName = resolved.Header.Name,
                SalesKitBomVersion = resolved.Header.Version,
            };
            Kits.Add(kit);

            foreach (var bomLine in resolved.Lines)
            {
                var line = new SalesOrderLine
                {
                    Id = IdGenerater.GetNextId(),
                    SalesOrderId = Id,
                    SalesOrderKitId = kit.Id,
                    BomLineId = bomLine.BomLineId,
                    LineNo = orderLineNo++,
                    ProductId = bomLine.ProductId,
                    Qty = resolved.KitQty * bomLine.Qty,
                    UomId = bomLine.UomId,
                    UnitPrice = ResolveUnitPrice(priceLookup, kit, bomLine.BomLineId, resolved.SalesKitBomId),
                    ShippedQty = 0,
                    ProductCode = bomLine.LineSnapshot.ProductCode,
                    ProductName = bomLine.LineSnapshot.ProductName,
                    UomSymbol = bomLine.LineSnapshot.UomSymbol,
                    UomName = bomLine.LineSnapshot.UomName,
                };

                line.LineAmount = line.Qty * line.UnitPrice;
                Lines.Add(line);
            }
        }
    }

    private void ApplyConfirmedLinePrices(IReadOnlyList<SalesOrderLinePriceCommand> linePrices)
    {
        var activeLines = Lines.Where(x => !x.IsDeleted).ToList();
        var priceById = linePrices.Where(x => x.Id > 0).ToDictionary(x => x.Id);

        foreach (var existing in activeLines)
        {
            if (!priceById.TryGetValue(existing.Id, out var commandLine))
            {
                throw new SalesOrderDomainException($"缺少明细[{existing.LineNo}]的单价");
            }

            existing.UnitPrice = commandLine.UnitPrice;
        }
    }

    private PriceLookup BuildPriceLookup(IReadOnlyList<SalesOrderLinePriceCommand> linePrices)
    {
        var byLineId = new Dictionary<long, decimal>();
        var byKitBomLine = new Dictionary<(long KitId, long BomLineId), decimal>();
        var byBomKitLine = new Dictionary<(long SalesKitBomId, long BomLineId), decimal>();

        foreach (var price in linePrices)
        {
            if (price.Id > 0)
            {
                byLineId[price.Id] = price.UnitPrice;
            }

            if (price.SalesOrderKitId > 0 && price.BomLineId > 0)
            {
                byKitBomLine[(price.SalesOrderKitId, price.BomLineId)] = price.UnitPrice;
            }

            if (price.SalesKitBomId > 0 && price.BomLineId > 0)
            {
                byBomKitLine[(price.SalesKitBomId, price.BomLineId)] = price.UnitPrice;
            }
        }

        var legacyByKitBomLine = Lines
            .Where(x => !x.IsDeleted && x.SalesOrderKitId.HasValue && x.BomLineId.HasValue)
            .ToDictionary(x => (x.SalesOrderKitId!.Value, x.BomLineId!.Value), x => x.UnitPrice);

        return new PriceLookup(byLineId, byKitBomLine, byBomKitLine, legacyByKitBomLine);
    }

    private static decimal ResolveUnitPrice(PriceLookup lookup, SalesOrderKit kit, long bomLineId, long salesKitBomId)
    {
        if (lookup.ByKitBomLine.TryGetValue((kit.Id, bomLineId), out var byKit))
        {
            return byKit;
        }

        if (lookup.ByBomKitLine.TryGetValue((salesKitBomId, bomLineId), out var byBom))
        {
            return byBom;
        }

        if (lookup.LegacyByKitBomLine.TryGetValue((kit.Id, bomLineId), out var legacy))
        {
            return legacy;
        }

        return 0;
    }

    private void RecalculateTotals()
    {
        foreach (var line in Lines.Where(x => !x.IsDeleted))
        {
            line.LineAmount = line.Qty * line.UnitPrice;
        }

        TotalAmount = Lines.Where(x => !x.IsDeleted).Sum(x => x.LineAmount);
    }

    private static string NormalizeCurrency(string? currency)
    {
        var value = string.IsNullOrWhiteSpace(currency) ? "CNY" : currency.Trim().ToUpperInvariant();
        return value.Length > Currency_MaxLength
            ? value[..Currency_MaxLength]
            : value;
    }

    private sealed record PriceLookup(
        Dictionary<long, decimal> ByLineId,
        Dictionary<(long KitId, long BomLineId), decimal> ByKitBomLine,
        Dictionary<(long SalesKitBomId, long BomLineId), decimal> ByBomKitLine,
        Dictionary<(long KitId, long BomLineId), decimal> LegacyByKitBomLine);
}
