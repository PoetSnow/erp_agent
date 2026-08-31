using NXAI.Sales.Domain.Aggregates;

namespace NXAI.Sales.Domain.Models;

public sealed class SalesOrderCreationCommand
{
    public string IdempotencyKey { get; init; } = string.Empty;
    public long ServiceRegionId { get; init; }
    public long? CustomerId { get; init; }
    public DateTime? OrderDate { get; init; }
    public int ChannelType { get; init; }
    public string ChannelSource { get; init; } = string.Empty;
    public string ExternalOrderNo { get; init; } = string.Empty;
    public int DeliveryMode { get; init; } = SalesOrder.DeliveryModeExpress;
    public string ConsigneeName { get; init; } = string.Empty;
    public string ConsigneeMobile { get; init; } = string.Empty;
    public string ConsigneeRegionCode { get; init; } = string.Empty;
    public string ConsigneeAddress { get; init; } = string.Empty;
    public string Currency { get; init; } = "CNY";
    public string Remark { get; init; } = string.Empty;
    public List<SalesOrderKitCommand> Kits { get; init; } = [];
    public List<SalesOrderLinePriceCommand> LinePrices { get; init; } = [];

    /// <summary>Application 经 Coordinator 解析后注入。</summary>
    public IReadOnlyList<ResolvedSalesKitContext> ResolvedKits { get; set; } = [];

    public void EnsureValid()
    {
        EnsureValidCore(
            ServiceRegionId,
            Kits,
            LinePrices,
            DeliveryMode,
            ConsigneeName,
            ConsigneeMobile,
            ConsigneeAddress,
            requireKits: true);
    }

    internal static void EnsureValidCore(
        long serviceRegionId,
        IReadOnlyList<SalesOrderKitCommand> kits,
        IReadOnlyList<SalesOrderLinePriceCommand> linePrices,
        int deliveryMode,
        string consigneeName,
        string consigneeMobile,
        string consigneeAddress,
        bool requireKits)
    {
        if (serviceRegionId <= 0)
        {
            throw new Exceptions.SalesOrderDomainException("请选择服务区域");
        }

        if (requireKits)
        {
            if (kits.Count == 0)
            {
                throw new Exceptions.SalesOrderDomainException("请至少添加一个销售套装");
            }

            foreach (var kit in kits)
            {
                kit.EnsureValid();
            }
        }

        foreach (var price in linePrices)
        {
            price.EnsureValid();
        }

        if (deliveryMode == SalesOrder.DeliveryModeExpress)
        {
            if (string.IsNullOrWhiteSpace(consigneeName))
            {
                throw new Exceptions.SalesOrderDomainException("走快递时收货人不能为空");
            }

            if (string.IsNullOrWhiteSpace(consigneeMobile))
            {
                throw new Exceptions.SalesOrderDomainException("走快递时收货手机不能为空");
            }

            if (string.IsNullOrWhiteSpace(consigneeAddress))
            {
                throw new Exceptions.SalesOrderDomainException("走快递时收货地址不能为空");
            }
        }
    }
}

public sealed class SalesOrderUpdateCommand
{
    public long ServiceRegionId { get; init; }
    public long? CustomerId { get; init; }
    public int ChannelType { get; init; }
    public string ChannelSource { get; init; } = string.Empty;
    public string ExternalOrderNo { get; init; } = string.Empty;
    public int DeliveryMode { get; init; } = SalesOrder.DeliveryModeExpress;
    public string ConsigneeName { get; init; } = string.Empty;
    public string ConsigneeMobile { get; init; } = string.Empty;
    public string ConsigneeRegionCode { get; init; } = string.Empty;
    public string ConsigneeAddress { get; init; } = string.Empty;
    public string Currency { get; init; } = "CNY";
    public string Remark { get; init; } = string.Empty;
    public List<SalesOrderKitCommand> Kits { get; init; } = [];
    public List<SalesOrderLinePriceCommand> LinePrices { get; init; } = [];

    public IReadOnlyList<ResolvedSalesKitContext> ResolvedKits { get; set; } = [];

    public void EnsureValid()
    {
        SalesOrderCreationCommand.EnsureValidCore(
            ServiceRegionId,
            Kits,
            LinePrices,
            DeliveryMode,
            ConsigneeName,
            ConsigneeMobile,
            ConsigneeAddress,
            requireKits: true);
    }

    public void EnsureConfirmedValid()
    {
        SalesOrderCreationCommand.EnsureValidCore(
            ServiceRegionId,
            Kits,
            LinePrices,
            DeliveryMode,
            ConsigneeName,
            ConsigneeMobile,
            ConsigneeAddress,
            requireKits: false);

        if (LinePrices.Count == 0)
        {
            throw new Exceptions.SalesOrderDomainException("销售明细不能为空");
        }
    }
}

public sealed class SalesOrderKitCommand
{
    public long SalesKitBomId { get; init; }
    public decimal KitQty { get; init; }

    public void EnsureValid()
    {
        if (SalesKitBomId <= 0)
        {
            throw new Exceptions.SalesOrderDomainException("销售套装无效");
        }

        if (KitQty <= 0)
        {
            throw new Exceptions.SalesOrderDomainException("套装数量必须大于 0");
        }
    }
}

public sealed class SalesOrderLinePriceCommand
{
    public long Id { get; init; }
    public long SalesOrderKitId { get; init; }
    public long SalesKitBomId { get; init; }
    public long BomLineId { get; init; }
    public decimal UnitPrice { get; init; }

    public void EnsureValid()
    {
        if (UnitPrice < 0)
        {
            throw new Exceptions.SalesOrderDomainException("单价不能为负数");
        }
    }
}
