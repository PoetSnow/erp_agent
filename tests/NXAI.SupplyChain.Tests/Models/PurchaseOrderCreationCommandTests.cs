using NXAI.SupplyChain.Domain.Aggregates;
using NXAI.SupplyChain.Domain.Exceptions;
using NXAI.SupplyChain.Domain.Models;

namespace NXAI.SupplyChain.Tests.Models;

public sealed class PurchaseOrderCreationCommandTests
{
    [Fact]
    public void EnsureValid_WhenLinesEmpty_Throws()
    {
        var command = new PurchaseOrderCreationCommand("key-1", 1, PurchaseOrder.CategoryMaterial, null, string.Empty, []);

        Assert.Throws<PurchaseOrderDomainException>(() => command.EnsureValid());
    }

    [Fact]
    public void EnsureValid_WhenValid_DoesNotThrow()
    {
        var command = new PurchaseOrderCreationCommand(
            "key-1",
            1,
            PurchaseOrder.CategoryMaterial,
            null,
            string.Empty,
            [new PurchaseOrderLineCommand(PurchaseOrderLine.LineTypeMaterial, 1, null, 2, 1, 10m, string.Empty)]);

        command.EnsureValid();
    }
}
