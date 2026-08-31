using NXAI.Sales.Domain.Aggregates;
using NXAI.Sales.Domain.Exceptions;
using NXAI.Sales.Domain.Models;

namespace NXAI.Sales.Tests.Models;

public sealed class SalesOrderCommandTests
{
    [Fact]
    public void EnsureValid_WhenOfflineWithoutConsignee_StillRequiresExpressFields()
    {
        var command = new SalesOrderCreationCommand
        {
            ServiceRegionId = 1,
            ChannelType = SalesOrder.ChannelTypeOffline,
            ConsigneeName = "张三",
            ConsigneeMobile = "13800000000",
            ConsigneeAddress = "测试地址",
            Kits =
            [
                new SalesOrderKitCommand { SalesKitBomId = 10, KitQty = 1 },
            ],
        };

        var exception = Record.Exception(() => command.EnsureValid());
        Assert.Null(exception);
    }

    [Fact]
    public void EnsureValid_WhenOnlineOrder_IsValid()
    {
        var command = new SalesOrderCreationCommand
        {
            ServiceRegionId = 1,
            ChannelType = 2,
            ConsigneeName = "张三",
            ConsigneeMobile = "13800000000",
            ConsigneeAddress = "测试地址",
            Kits =
            [
                new SalesOrderKitCommand { SalesKitBomId = 10, KitQty = 1 },
            ],
        };

        var exception = Record.Exception(() => command.EnsureValid());
        Assert.Null(exception);
    }

    [Fact]
    public void EnsureValid_WhenKitsEmpty_Throws()
    {
        var command = new SalesOrderCreationCommand
        {
            ServiceRegionId = 1,
            ConsigneeName = "张三",
            ConsigneeMobile = "13800000000",
            ConsigneeAddress = "测试地址",
            Kits = [],
        };

        var ex = Assert.Throws<SalesOrderDomainException>(() => command.EnsureValid());
        Assert.Contains("销售套装", ex.Message);
    }

    [Fact]
    public void EnsureValid_WhenNoServiceRegion_Throws()
    {
        var command = new SalesOrderCreationCommand
        {
            ConsigneeName = "张三",
            ConsigneeMobile = "13800000000",
            ConsigneeAddress = "测试地址",
            Kits =
            [
                new SalesOrderKitCommand { SalesKitBomId = 10, KitQty = 1 },
            ],
        };

        var ex = Assert.Throws<SalesOrderDomainException>(() => command.EnsureValid());
        Assert.Contains("服务区域", ex.Message);
    }

    [Fact]
    public void EnsureValid_WhenExpressWithoutConsignee_Throws()
    {
        var command = new SalesOrderCreationCommand
        {
            ServiceRegionId = 1,
            DeliveryMode = SalesOrder.DeliveryModeExpress,
            Kits =
            [
                new SalesOrderKitCommand { SalesKitBomId = 10, KitQty = 1 },
            ],
        };

        var ex = Assert.Throws<SalesOrderDomainException>(() => command.EnsureValid());
        Assert.Contains("收货人", ex.Message);
    }

    [Fact]
    public void LinePriceCommand_WhenNegativeUnitPrice_Throws()
    {
        var line = new SalesOrderLinePriceCommand { UnitPrice = -1 };

        var ex = Assert.Throws<SalesOrderDomainException>(() => line.EnsureValid());
        Assert.Contains("单价不能为负数", ex.Message);
    }
}
