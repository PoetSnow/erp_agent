using NXAI.Manufacturing.Domain.Aggregates;
using NXAI.Manufacturing.Domain.Constants;
using NXAI.Manufacturing.Domain.Exceptions;
using NXAI.Manufacturing.Domain.Models;

namespace NXAI.Manufacturing.Tests.Domain;

/// <summary>
/// 生产工单聚合根行为测试。
/// </summary>
public sealed class WorkOrderAggregateTests
{
    public WorkOrderAggregateTests() => TestAssemblyInitializer.EnsureInitialized();

    [Fact]
    public void Create_WhenValid_SetsDraftStatus()
    {
        var workOrder = WorkOrder.Create(CreateCommand(plannedQty: 10), "WO202601010001");

        Assert.Equal(WorkOrder.StatusDraft, workOrder.Status);
        Assert.Equal("WO202601010001", workOrder.WorkOrderNo);
        Assert.Equal(10, workOrder.PlannedQty);
        Assert.Equal(0, workOrder.CompletedQty);
    }

    [Fact]
    public void Create_WhenPlannedQtyInvalid_Throws()
    {
        Assert.Throws<WorkOrderDomainException>(() =>
            WorkOrder.Create(CreateCommand(plannedQty: 0)));
    }

    [Fact]
    public void UpdateDraft_WhenDraft_UpdatesFields()
    {
        var workOrder = WorkOrder.Create(CreateCommand(), "WO-OLD");
        workOrder.UpdateDraft(new WorkOrderUpdateCommand
        {
            WorkOrderNo = "WO-NEW",
            FinishedProductId = 2,
            BomId = 3,
            PlannedQty = 20,
            IssueWarehouseId = 4,
            ReceiptWarehouseId = 5,
            Remark = "updated",
        });

        Assert.Equal("WO-NEW", workOrder.WorkOrderNo);
        Assert.Equal(20, workOrder.PlannedQty);
        Assert.Equal("updated", workOrder.Remark);
    }

    [Fact]
    public void UpdateDraft_WhenReleased_Throws()
    {
        var workOrder = WorkOrder.Create(CreateCommand());
        workOrder.Release();

        Assert.Throws<WorkOrderDomainException>(() => workOrder.UpdateDraft(new WorkOrderUpdateCommand
        {
            FinishedProductId = 1,
            BomId = 1,
            PlannedQty = 5,
            IssueWarehouseId = 1,
            ReceiptWarehouseId = 2,
        }));
    }

    [Fact]
    public void Release_WhenDraft_SetsReleasedStatus()
    {
        var workOrder = WorkOrder.Create(CreateCommand());
        workOrder.Release();
        Assert.Equal(WorkOrder.StatusReleased, workOrder.Status);
    }

    [Fact]
    public void Release_WhenReleased_Throws()
    {
        var workOrder = WorkOrder.Create(CreateCommand());
        workOrder.Release();

        Assert.Throws<WorkOrderDomainException>(() => workOrder.Release());
    }

    [Fact]
    public void Cancel_WhenDraftWithoutFacts_SetsCancelledStatus()
    {
        var workOrder = WorkOrder.Create(CreateCommand());
        workOrder.Cancel(EmptyCancelContext());
        Assert.Equal(WorkOrder.StatusCancelled, workOrder.Status);
    }

    [Fact]
    public void Cancel_WhenHasPostedIssues_Throws()
    {
        var workOrder = WorkOrder.Create(CreateCommand());
        workOrder.Release();

        Assert.Throws<WorkOrderDomainException>(() =>
            workOrder.Cancel(new WorkOrderCancelContext { HasPostedIssues = true }));
    }

    [Fact]
    public void Cancel_WhenInProgress_Throws()
    {
        var workOrder = WorkOrder.Create(CreateCommand());
        workOrder.Release();
        workOrder.MarkInProgress();

        Assert.Throws<WorkOrderDomainException>(() => workOrder.Cancel(EmptyCancelContext()));
    }

    [Fact]
    public void MarkInProgress_SetsActualStartTime()
    {
        var workOrder = WorkOrder.Create(CreateCommand());
        workOrder.Release();

        workOrder.MarkInProgress();

        Assert.Equal(WorkOrder.StatusInProgress, workOrder.Status);
        Assert.NotNull(workOrder.ActualStartTime);
    }

    [Fact]
    public void RecordProductionInbound_WhenReachesPlannedQty_CompletesWorkOrder()
    {
        var workOrder = WorkOrder.Create(CreateCommand(plannedQty: 2));
        workOrder.Release();
        workOrder.MarkInProgress();

        workOrder.RecordProductionInbound(2);

        Assert.Equal(2, workOrder.CompletedQty);
        Assert.Equal(WorkOrder.StatusCompleted, workOrder.Status);
        Assert.NotNull(workOrder.ActualEndTime);
    }

    private static WorkOrderCreationCommand CreateCommand(decimal plannedQty = 1) => new()
    {
        FinishedProductId = 1,
        BomId = 1,
        PlannedQty = plannedQty,
        IssueWarehouseId = 1,
        ReceiptWarehouseId = 2,
    };

    private static WorkOrderCancelContext EmptyCancelContext() => new();
}
