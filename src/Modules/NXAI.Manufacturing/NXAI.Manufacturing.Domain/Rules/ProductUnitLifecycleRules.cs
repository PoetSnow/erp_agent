using NXAI.Manufacturing.Domain.Aggregates;
using NXAI.Manufacturing.Domain.Constants;
using NXAI.Manufacturing.Domain.Exceptions;
using NXAI.Manufacturing.Domain.Models;

namespace NXAI.Manufacturing.Domain.Rules;

/// <summary>
/// 生产 Unit 生命周期规则：纯函数，不发起 I/O。
/// </summary>
public static class ProductUnitLifecycleRules
{
    /// <summary>校验 Unit 是否允许绑定关键件 SN。</summary>
    public static void EnsureCanBindComponents(ProductUnit unit, IReadOnlyList<SerialBomBindLine> requiredLines)
    {
        if (unit.LifecycleStatus != ProductUnitLifecycleStatuses.TestPassed)
        {
            throw new ProductUnitDomainException("仅测试通过后可绑定关键件 SN");
        }

        if (requiredLines.Count == 0)
        {
            throw new ProductUnitDomainException("当前 BOM 无需要绑定的序列号物料");
        }
    }

    /// <summary>校验绑定提交是否与 BOM 要求一致。</summary>
    public static void ValidateBindSubmission(
        IReadOnlyList<(long BomLineId, long MaterialId, string ComponentSn)> components,
        IReadOnlyList<SerialBomBindLine> requiredLines)
    {
        if (components.Count == 0)
        {
            throw new ProductUnitDomainException("请录入 BOM 要求的全部序列号物料 SN");
        }

        var duplicateLines = components
            .GroupBy(x => x.BomLineId)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToList();
        if (duplicateLines.Count > 0)
        {
            throw new ProductUnitDomainException("同一 BOM 行不可重复绑定");
        }

        var requiredIds = requiredLines.Select(x => x.BomLineId).ToHashSet();
        var submittedIds = components.Select(x => x.BomLineId).ToHashSet();
        if (!requiredIds.SetEquals(submittedIds))
        {
            throw new ProductUnitDomainException("须按 BOM 录入全部序列号物料 SN，且不可增减行");
        }

        var lineMap = requiredLines.ToDictionary(x => x.BomLineId);
        foreach (var item in components)
        {
            if (!lineMap.TryGetValue(item.BomLineId, out var line))
            {
                throw new ProductUnitDomainException($"BOM 行[{item.BomLineId}]无效");
            }

            if (item.MaterialId != line.MaterialId)
            {
                throw new ProductUnitDomainException($"BOM 行「{line.DisplayName}」物料不匹配");
            }

            if (string.IsNullOrWhiteSpace(item.ComponentSn))
            {
                throw new ProductUnitDomainException($"BOM 行「{line.DisplayName}」须录入物料 SN");
            }
        }

        var sns = components
            .Select(x => x.ComponentSn.Trim())
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .ToList();
        if (sns.Distinct(StringComparer.OrdinalIgnoreCase).Count() != sns.Count)
        {
            throw new ProductUnitDomainException("物料 SN 不能重复");
        }
    }

    /// <summary>校验封盖前是否已绑定全部 BOM 序列号物料。</summary>
    public static void EnsureRequiredComponentsBound(
        IReadOnlyList<SerialBomBindLine> requiredLines,
        IReadOnlyCollection<long> boundBomLineIds)
    {
        if (requiredLines.Count == 0)
        {
            return;
        }

        var missing = requiredLines
            .Where(x => !boundBomLineIds.Contains(x.BomLineId))
            .Select(x => x.DisplayName)
            .ToList();
        if (missing.Count > 0)
        {
            throw new ProductUnitDomainException($"封盖前须绑定 BOM 序列号物料：{string.Join("、", missing)}");
        }
    }

    /// <summary>校验批量成品入库 Unit 集合。</summary>
    public static void ValidateProductionInboundBatch(IReadOnlyList<ProductUnit> units)
    {
        if (units.Count == 0)
        {
            throw new ProductUnitDomainException("请选择待入库 Unit");
        }

        if (units.Any(x => x.LifecycleStatus != ProductUnitLifecycleStatuses.Sealed))
        {
            throw new ProductUnitDomainException("仅已封盖 Unit 可成品入库");
        }

        if (units.Select(x => x.WorkOrderId).Distinct().Count() > 1)
        {
            throw new ProductUnitDomainException("批量入库 Unit 须属于同一工单");
        }
    }
}
