using NXAI.Manufacturing.Domain.Aggregates;
using NXAI.Manufacturing.Domain.Constants;
using NXAI.Manufacturing.Domain.Exceptions;
using NXAI.Manufacturing.Domain.Models;
using NXAI.Manufacturing.Domain.Rules;

namespace NXAI.Manufacturing.Tests.Domain;

/// <summary>
/// 生产 Unit 聚合根行为测试。
/// </summary>
public sealed class ProductUnitAggregateTests
{
    public ProductUnitAggregateTests() => TestAssemblyInitializer.EnsureInitialized();

    [Fact]
    public void Create_WhenWorkOrderExists_SetsAssemblingStatus()
    {
        var workOrder = new WorkOrder
        {
            Id = 10,
            FinishedProductId = 200,
            BomId = 300,
        };

        var unit = ProductUnit.Create(workOrder, "测试");

        Assert.Equal(workOrder.Id, unit.WorkOrderId);
        Assert.Equal(ProductUnit.StatusAssembling, unit.LifecycleStatus);
        Assert.Equal("测试", unit.Remark);
    }

    [Fact]
    public void RecordTest_WhenAssembling_SetsTestPassedStatus()
    {
        var unit = CreateUnit(ProductUnit.StatusAssembling);
        var test = unit.RecordTest(passed: true, failReason: string.Empty, testRound: 1);

        Assert.Equal(ProductUnit.StatusTestPassed, unit.LifecycleStatus);
        Assert.NotNull(unit.TestPassedTime);
        Assert.True(test.Passed);
    }

    [Fact]
    public void RecordTest_WhenSealed_Throws()
    {
        var unit = CreateUnit(ProductUnit.StatusSealed);

        Assert.Throws<ProductUnitDomainException>(() =>
            unit.RecordTest(passed: true, failReason: string.Empty, testRound: 1));
    }

    [Fact]
    public void EnsureCanBindComponents_WhenNotTestPassed_Throws()
    {
        var unit = CreateUnit(ProductUnit.StatusAssembling);

        Assert.Throws<ProductUnitDomainException>(() =>
            unit.EnsureCanBindComponents([CreateSerialBomLine(1001, 100)]));
    }

    [Fact]
    public void ValidateBindSubmission_WhenDuplicateBomLineId_Throws()
    {
        var requiredLines = new[] { CreateSerialBomLine(1001, 100) };

        Assert.Throws<ProductUnitDomainException>(() =>
            ProductUnitLifecycleRules.ValidateBindSubmission(
            [
                (1001, 100, "SN001"),
                (1001, 100, "SN002"),
            ],
            requiredLines));
    }

    [Fact]
    public void EnsureCanSeal_WhenRequiredComponentsMissing_Throws()
    {
        var unit = CreateUnit(ProductUnit.StatusTestPassed);
        var requiredLines = new[] { CreateSerialBomLine(1001, 100) };

        Assert.Throws<ProductUnitDomainException>(() =>
            unit.EnsureCanSeal(requiredLines, []));
    }

    [Fact]
    public void Seal_WhenTestPassed_SetsSealedStatus()
    {
        var unit = CreateUnit(ProductUnit.StatusTestPassed);
        unit.Seal($"PU{DateTime.Now:yyyyMMdd}0001");

        Assert.Equal(ProductUnit.StatusSealed, unit.LifecycleStatus);
        Assert.False(string.IsNullOrWhiteSpace(unit.ProductSn));
        Assert.NotNull(unit.SealedTime);
    }

    [Fact]
    public void ValidateProductionInboundBatch_WhenNotSealed_Throws()
    {
        var units = new[] { CreateUnit(ProductUnit.StatusTestPassed) };

        Assert.Throws<ProductUnitDomainException>(() =>
            ProductUnitLifecycleRules.ValidateProductionInboundBatch(units));
    }

    private static ProductUnit CreateUnit(int lifecycleStatus) => new()
    {
        Id = 1,
        WorkOrderId = 10,
        ProductId = 200,
        BomId = 300,
        LifecycleStatus = lifecycleStatus,
    };

    private static SerialBomBindLine CreateSerialBomLine(long id, long materialId) => new()
    {
        BomLineId = id,
        MaterialId = materialId,
        DisplayName = $"M{materialId} - Material {materialId}",
    };
}
