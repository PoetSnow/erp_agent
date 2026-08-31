using NXAI.SupplyChain.Domain.Aggregates;
using NXAI.SupplyChain.Domain.Exceptions;
using NXAI.SupplyChain.Domain.Models;

namespace NXAI.SupplyChain.Tests.Domain;

public sealed class PurchaseOrderAggregateTests
{
    [Fact]
    public void AddLine_WhenDraft_AddsLineAndRecalculatesTotal()
    {
        var order = CreateDraftOrder();

        var line = order.AddLine(
            new PurchaseOrderLineCommand(PurchaseOrderLine.LineTypeMaterial, 10, null, 5, 1, 12.5m, string.Empty),
            lineId: 1001);

        Assert.Equal(1001, line.Id);
        Assert.Equal(62.5m, order.TotalAmount);
        Assert.Single(order.Lines);
    }

    [Fact]
    public void AddLine_WhenDuplicateMaterial_Throws()
    {
        var order = CreateDraftOrder();
        order.AddLine(new PurchaseOrderLineCommand(PurchaseOrderLine.LineTypeMaterial, 10, null, 5, 1, 10m, string.Empty), 1001);

        Assert.Throws<PurchaseOrderDomainException>(() =>
            order.AddLine(new PurchaseOrderLineCommand(PurchaseOrderLine.LineTypeMaterial, 10, null, 3, 1, 10m, string.Empty), 1002));
    }

    [Fact]
    public void AddLine_WhenDuplicateProduct_Throws()
    {
        var order = CreateDraftOrder();
        order.AddLine(new PurchaseOrderLineCommand(PurchaseOrderLine.LineTypeProduct, null, 20, 2, 1, 10m, string.Empty), 1001);

        Assert.Throws<PurchaseOrderDomainException>(() =>
            order.AddLine(new PurchaseOrderLineCommand(PurchaseOrderLine.LineTypeProduct, null, 20, 1, 1, 10m, string.Empty), 1002));
    }

    [Fact]
    public void Confirm_WhenHasLines_ChangesStatusToConfirmed()
    {
        var order = CreateDraftOrder();
        order.AddLine(new PurchaseOrderLineCommand(PurchaseOrderLine.LineTypeMaterial, 10, null, 2, 1, 10m, string.Empty), 1001);

        order.Confirm();

        Assert.Equal(PurchaseOrder.ConfirmedStatus, order.Status);
    }

    [Fact]
    public void Confirm_WhenNoLines_Throws()
    {
        var order = CreateDraftOrder();

        Assert.Throws<PurchaseOrderDomainException>(() => order.Confirm());
    }

    [Fact]
    public void Cancel_WhenDraft_SetsCancelledStatus()
    {
        var order = CreateDraftOrder();
        order.Cancel();
        Assert.Equal(PurchaseOrder.CancelledStatus, order.Status);
    }

    [Fact]
    public void Cancel_WhenConfirmedWithoutReceipt_SetsCancelledStatus()
    {
        var order = CreateDraftOrder();
        order.AddLine(new PurchaseOrderLineCommand(PurchaseOrderLine.LineTypeMaterial, 10, null, 2, 1, 10m, string.Empty), 1001);
        order.Confirm();

        order.Cancel();

        Assert.Equal(PurchaseOrder.CancelledStatus, order.Status);
    }

    [Fact]
    public void Cancel_WhenPartialReceived_Throws()
    {
        var order = CreateDraftOrder();
        order.AddLine(new PurchaseOrderLineCommand(PurchaseOrderLine.LineTypeMaterial, 10, null, 2, 1, 10m, string.Empty), 1001);
        order.Confirm();
        order.RecordReceipt(1001, 1);

        Assert.Throws<PurchaseOrderDomainException>(() => order.Cancel());
    }

    private static PurchaseOrder CreateDraftOrder() =>
        new(
            id: 1,
            orderNo: "PO202601010001",
            supplierId: 100,
            purchaseCategory: PurchaseOrder.CategoryMaterial,
            orderDate: new DateTime(2026, 1, 1),
            expectedDate: null,
            remark: string.Empty,
            idempotencyKey: Guid.NewGuid().ToString("N"));
}
