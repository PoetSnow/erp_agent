using NXAI.Manufacturing.Domain.Aggregates;
using NXAI.Manufacturing.Domain.Constants;
using NXAI.Manufacturing.Domain.Exceptions;
using NXAI.Manufacturing.Domain.Models;

namespace NXAI.Manufacturing.Tests.Domain;

/// <summary>
/// 领料单聚合根行为测试。
/// </summary>
public sealed class WorkOrderIssueAggregateTests
{
    public WorkOrderIssueAggregateTests() => TestAssemblyInitializer.EnsureInitialized();

    [Fact]
    public void CreateDraft_WhenValid_CreatesDraftIssueWithLines()
    {
        var workOrder = CreateWorkOrder();
        var bomLines = new[]
        {
            new ManufacturingBomLineInfo
            {
                Id = 1,
                BomId = 1,
                MaterialId = 100,
                Qty = 2,
                LossRate = 0,
                UomId = 1,
                SortNo = 1,
            },
        };

        var result = WorkOrderIssue.CreateDraft(
            new WorkOrderIssueCreationCommand
            {
                WorkOrderId = workOrder.Id,
                BomLines = bomLines,
            },
            workOrder,
            postedQtyByBomLine: new Dictionary<long, decimal>(),
            hasDraftIssue: false);

        Assert.Equal(WorkOrderIssue.StatusDraft, result.Issue.Status);
        Assert.Single(result.Lines);
        Assert.Equal(20, result.Lines[0].IssuedQty);
    }

    [Fact]
    public void CreateDraft_WhenHasDraftIssue_Throws()
    {
        var workOrder = CreateWorkOrder();

        Assert.Throws<WorkOrderIssueDomainException>(() =>
            WorkOrderIssue.CreateDraft(
                new WorkOrderIssueCreationCommand { WorkOrderId = workOrder.Id, BomLines = [] },
                workOrder,
                new Dictionary<long, decimal>(),
                hasDraftIssue: true));
    }

    [Fact]
    public void CancelDraft_WhenDraft_Succeeds()
    {
        var issue = new WorkOrderIssue { Status = WorkOrderIssue.StatusDraft };
        issue.CancelDraft();
    }

    [Fact]
    public void CancelDraft_WhenPosted_Throws()
    {
        var issue = new WorkOrderIssue { Status = WorkOrderIssue.StatusPosted };

        Assert.Throws<WorkOrderIssueDomainException>(() => issue.CancelDraft());
    }

    private static WorkOrder CreateWorkOrder() => new()
    {
        Id = 1,
        Status = WorkOrder.StatusReleased,
        PlannedQty = 10,
        IssueWarehouseId = 5,
    };
}
