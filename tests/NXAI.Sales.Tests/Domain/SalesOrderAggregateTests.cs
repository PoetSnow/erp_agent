using NXAI.Sales.Domain.Aggregates;
using NXAI.Sales.Domain.Exceptions;
using NXAI.Sales.Domain.Models;
using NXAI.Sales.Domain.Rules;
using NXAI.Sales.Tests.TestHelpers;

namespace NXAI.Sales.Tests.Domain;

public sealed class SalesOrderAggregateTests
{
    public SalesOrderAggregateTests() => TestAssemblyInitializer.EnsureInitialized();

    [Fact]
    public void Create_WhenValid_CalculatesTotalAmount()
    {
        var order = SalesOrder.Create(new SalesOrderCreationCommand
        {
            ServiceRegionId = 1,
            ConsigneeName = "张三",
            ConsigneeMobile = "13800000000",
            ConsigneeAddress = "测试地址",
            Kits =
            [
                new SalesOrderKitCommand { SalesKitBomId = 100, KitQty = 1 },
            ],
            LinePrices =
            [
                new SalesOrderLinePriceCommand { SalesKitBomId = 100, BomLineId = 1001, UnitPrice = 100 },
                new SalesOrderLinePriceCommand { SalesKitBomId = 100, BomLineId = 1002, UnitPrice = 50 },
            ],
            ResolvedKits =
            [
                new ResolvedSalesKitContext
                {
                    SalesKitBomId = 100,
                    KitQty = 1,
                    Header = new SalesKitBomHeaderSnapshot { Id = 100, Code = "SK-1", Name = "套装1", Version = "V1" },
                    Lines =
                    [
                        new ResolvedSalesKitLineContext
                        {
                            BomLineId = 1001,
                            ProductId = 10,
                            Qty = 2,
                            UomId = 1,
                            LineSnapshot = new SalesOrderLineSnapshotInfo
                            {
                                ProductCode = "P-001",
                                ProductName = "四诊仪",
                                UomSymbol = "pcs",
                                UomName = "台",
                            },
                        },
                        new ResolvedSalesKitLineContext
                        {
                            BomLineId = 1002,
                            ProductId = 11,
                            Qty = 1,
                            UomId = 1,
                            LineSnapshot = new SalesOrderLineSnapshotInfo
                            {
                                ProductCode = "P-002",
                                ProductName = "传感器",
                                UomSymbol = "pcs",
                                UomName = "台",
                            },
                        },
                    ],
                },
            ],
        }, "SO202601010001");

        Assert.Equal(250m, order.TotalAmount);
        Assert.Equal(2, order.Lines.Count);
        Assert.All(order.Lines, line => Assert.Equal(line.Qty * line.UnitPrice, line.LineAmount));
    }

    [Fact]
    public void Confirm_WhenExpressWithoutConsignee_Throws()
    {
        var order = CreateDraftOrderWithLine();
        order.DeliveryMode = SalesOrder.DeliveryModeExpress;
        order.ConsigneeName = string.Empty;

        var ex = Assert.Throws<SalesOrderDomainException>(() => order.Confirm());

        Assert.Contains("收货人", ex.Message);
    }

    [Fact]
    public void RecordShipment_WhenExceedsQty_Throws()
    {
        var line = new SalesOrderLine
        {
            Id = 1001,
            SalesOrderId = 1,
            LineNo = 1,
            ProductId = 10,
            Qty = 5,
            UomId = 1,
            ShippedQty = 4,
        };
        var order = CreateDraftOrderWithLine(line);
        order.Status = SalesOrder.StatusConfirmed;

        var ex = Assert.Throws<SalesOrderDomainException>(() =>
            order.RecordShipment(line.Id, 2));

        Assert.Contains("出库数量超过销售数量", ex.Message);
    }

    [Fact]
    public void RecordShipment_WhenFullyShipped_SetsCompletedStatus()
    {
        var line = new SalesOrderLine
        {
            Id = 1001,
            SalesOrderId = 1,
            LineNo = 1,
            ProductId = 10,
            Qty = 5,
            UomId = 1,
            ShippedQty = 4,
        };
        var order = CreateDraftOrderWithLine(line);
        order.Status = SalesOrder.StatusPartialShipped;

        order.RecordShipment(line.Id, 1);

        Assert.Equal(SalesOrder.StatusCompleted, order.Status);
        Assert.Equal(5, line.ShippedQty);
    }

    private static SalesOrder CreateDraftOrderWithLine(SalesOrderLine? line = null)
    {
        line ??= new SalesOrderLine
        {
            Id = 1001,
            SalesOrderId = 1,
            LineNo = 1,
            ProductId = 10,
            Qty = 1,
            UomId = 1,
        };

        var order = new SalesOrder
        {
            Id = 1,
            OrderNo = "SO202601010001",
            IdempotencyKey = "key",
            ServiceRegionId = 1,
            OrderDate = DateTime.Now,
            Status = SalesOrder.StatusDraft,
            ConsigneeName = "张三",
            ConsigneeMobile = "13800000000",
            ConsigneeAddress = "测试地址",
        };
        order.Lines.Add(line);
        return order;
    }
}

public sealed class SalesOutboundBlockRulesTests
{
    [Fact]
    public void EnsureNoActiveOutbound_WhenActiveExists_Throws()
    {
        var ex = Assert.Throws<SalesOrderDomainException>(() =>
            SalesOutboundBlockRules.EnsureNoActiveOutbound(hasActiveOutbound: true));

        Assert.Contains("出库单", ex.Message);
    }

    [Fact]
    public void EnsureNoActiveOutbound_WhenNone_DoesNotThrow() =>
        SalesOutboundBlockRules.EnsureNoActiveOutbound(hasActiveOutbound: false);
}
