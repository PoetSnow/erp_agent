using NXAI.Infra.IdGenerater.Yitter;
using NXAI.Infra.Repository;
using NXAI.Manufacturing.Domain.Constants;
using NXAI.Manufacturing.Domain.Entities;
using NXAI.Manufacturing.Domain.Exceptions;
using NXAI.Manufacturing.Domain.Exceptions;
using NXAI.Manufacturing.Domain.Models;
using NXAI.Manufacturing.Domain.Rules;

namespace NXAI.Manufacturing.Domain.Aggregates;

/// <summary>
/// 生产 Unit 聚合根（同时作为 EF 实体持久化）。
/// </summary>
public class ProductUnit : EfFullAuditEntity, ISoftDelete
{
    public const int StatusAssembling = ProductUnitLifecycleStatuses.Assembling;
    public const int StatusTesting = ProductUnitLifecycleStatuses.Testing;
    public const int StatusTestFailed = ProductUnitLifecycleStatuses.TestFailed;
    public const int StatusTestPassed = ProductUnitLifecycleStatuses.TestPassed;
    public const int StatusSealed = ProductUnitLifecycleStatuses.Sealed;
    public const int StatusInbound = ProductUnitLifecycleStatuses.Inbound;

    /// <summary>成品 SN 最大长度。</summary>
    public static readonly int ProductSn_MaxLength = 64;
    /// <summary>备注最大长度。</summary>
    public static readonly int Remark_MaxLength = 512;

    /// <summary>所属工单 Id。</summary>
    public long WorkOrderId { get; set; }

    /// <summary>生产成品 Id。</summary>
    public long ProductId { get; set; }

    /// <summary>生产 BOM Id。</summary>
    public long BomId { get; set; }

    /// <summary>成品 SN（封盖后分配）。</summary>
    public string? ProductSn { get; set; }

    /// <summary>生命周期状态。</summary>
    public int LifecycleStatus { get; set; }

    /// <summary>硬件配置 JSON。</summary>
    public string? HardwareProfileJson { get; set; }

    /// <summary>测试通过时间。</summary>
    public DateTime? TestPassedTime { get; set; }

    /// <summary>封盖时间。</summary>
    public DateTime? SealedTime { get; set; }

    /// <summary>关联成品入库单 Id。</summary>
    public long? StockInboundId { get; set; }

    /// <summary>备注。</summary>
    public string Remark { get; set; } = string.Empty;

    /// <summary>软删除。</summary>
    public bool IsDeleted { get; set; }

    /// <summary>在工单下创建组装中 Unit。</summary>
    public static ProductUnit Create(WorkOrder workOrder, string remark) => new()
    {
        Id = IdGenerater.GetNextId(),
        WorkOrderId = workOrder.Id,
        ProductId = workOrder.FinishedProductId,
        BomId = workOrder.BomId,
        LifecycleStatus = StatusAssembling,
        Remark = remark ?? string.Empty,
    };

    /// <summary>校验并准备绑定关键件（不含库存 Port 副作用）。</summary>
    public void EnsureCanBindComponents(IReadOnlyList<SerialBomBindLine> requiredLines) =>
        ProductUnitLifecycleRules.EnsureCanBindComponents(this, requiredLines);

    /// <summary>更新硬件配置 JSON。</summary>
    public void ApplyHardwareProfile(string? hardwareProfileJson)
    {
        if (!string.IsNullOrWhiteSpace(hardwareProfileJson))
        {
            HardwareProfileJson = hardwareProfileJson;
        }
    }

    /// <summary>记录测试结果并返回待持久化的测试记录实体。</summary>
    public ProductUnitTest RecordTest(bool passed, string failReason, int testRound)
    {
        if (LifecycleStatus is not StatusAssembling and not StatusTesting and not StatusTestFailed)
        {
            throw new ProductUnitDomainException("当前状态不可提交测试结果");
        }

        if (LifecycleStatus is StatusAssembling or StatusTestFailed)
        {
            LifecycleStatus = StatusTesting;
        }

        if (passed)
        {
            LifecycleStatus = StatusTestPassed;
            TestPassedTime = DateTime.Now;
        }
        else
        {
            LifecycleStatus = StatusTestFailed;
        }

        return new ProductUnitTest
        {
            Id = IdGenerater.GetNextId(),
            ProductUnitId = Id,
            TestRound = testRound,
            Passed = passed,
            FailReason = failReason ?? string.Empty,
            TestedTime = DateTime.Now,
        };
    }

    /// <summary>校验封盖前置条件。</summary>
    public void EnsureCanSeal(
        IReadOnlyList<SerialBomBindLine> requiredLines,
        IReadOnlyCollection<long> boundBomLineIds)
    {
        if (LifecycleStatus != StatusTestPassed)
        {
            throw new ProductUnitDomainException("仅测试通过状态可封盖");
        }

        ProductUnitLifecycleRules.EnsureRequiredComponentsBound(requiredLines, boundBomLineIds);
    }

    /// <summary>分配成品 SN 并标记已封盖。</summary>
    public void Seal(string productSn)
    {
        ProductSn = productSn;
        LifecycleStatus = StatusSealed;
        SealedTime = DateTime.Now;
    }

    /// <summary>标记成品已入库。</summary>
    public void MarkInbound(long stockInboundId)
    {
        LifecycleStatus = StatusInbound;
        StockInboundId = stockInboundId;
    }
}
