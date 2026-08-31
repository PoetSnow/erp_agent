using NXAI.SupplyChain.Domain.Constants;

namespace NXAI.SupplyChain.Tests.Domain;

public sealed class InventorySerialStatusTests
{
    [Fact]
    public void StatusValues_AreDistinct()
    {
        var values = new[]
        {
            InventorySerialStatus.InStock,
            InventorySerialStatus.Issued,
            InventorySerialStatus.Assembled,
            InventorySerialStatus.Returned,
            InventorySerialStatus.Sold,
            InventorySerialStatus.ReturnedToSupplier,
        };

        Assert.Equal(values.Length, values.Distinct().Count());
    }
}
