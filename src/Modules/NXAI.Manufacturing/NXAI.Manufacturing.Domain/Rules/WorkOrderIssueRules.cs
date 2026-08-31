using NXAI.Infra.IdGenerater.Yitter;
using NXAI.Manufacturing.Domain.Aggregates;
using NXAI.Manufacturing.Domain.Constants;
using NXAI.Manufacturing.Domain.Entities;
using NXAI.Manufacturing.Domain.Exceptions;
using NXAI.Manufacturing.Domain.Models;

namespace NXAI.Manufacturing.Domain.Rules;

/// <summary>
/// 领料单规则：纯函数，不发起 I/O。
/// </summary>
public static class WorkOrderIssueRules
{
    /// <summary>校验工单状态是否允许领料。</summary>
    public static void EnsureWorkOrderCanIssue(int workOrderStatus)
    {
        if (workOrderStatus is not WorkOrderStatuses.Released and not WorkOrderStatuses.InProgress)
        {
            throw new WorkOrderIssueDomainException("仅已下达或生产中的工单可领料");
        }
    }

    /// <summary>根据 BOM 与已过账数量生成草稿明细行。</summary>
    public static IReadOnlyList<WorkOrderIssueLine> BuildDraftLines(
        long issueId,
        WorkOrder workOrder,
        IReadOnlyList<ManufacturingBomLineInfo> bomLines,
        IReadOnlyDictionary<long, decimal> postedQtyByBomLine)
    {
        if (bomLines.Count == 0)
        {
            throw new WorkOrderIssueDomainException("生产 BOM 无物料明细");
        }

        var lineNo = 1;
        var createdLines = new List<WorkOrderIssueLine>();
        foreach (var bomLine in bomLines.OrderBy(x => x.SortNo))
        {
            if (!bomLine.MaterialId.HasValue)
            {
                continue;
            }

            var totalRequired = bomLine.Qty * (1 + bomLine.LossRate) * workOrder.PlannedQty;
            var postedQty = postedQtyByBomLine.GetValueOrDefault(bomLine.Id, 0);
            var remaining = totalRequired - postedQty;
            if (remaining <= 0)
            {
                continue;
            }

            createdLines.Add(new WorkOrderIssueLine
            {
                Id = IdGenerater.GetNextId(),
                WorkOrderIssueId = issueId,
                LineNo = lineNo++,
                MaterialId = bomLine.MaterialId.Value,
                BomLineId = bomLine.Id,
                RequiredQty = totalRequired,
                IssuedQty = remaining,
                UomId = bomLine.UomId,
            });
        }

        if (createdLines.Count == 0)
        {
            throw new WorkOrderIssueDomainException("该工单 BOM 物料已全部领齐");
        }

        return createdLines;
    }

    /// <summary>应用草稿更新到明细行，返回活跃行与序列号映射。</summary>
    public static (IReadOnlyList<WorkOrderIssueLine> ActiveLines, Dictionary<long, List<string>> SerialByLine) ApplyDraftUpdate(
        WorkOrderIssue issue,
        IList<WorkOrderIssueLine> lines,
        WorkOrderIssueUpdateCommand command,
        IReadOnlyDictionary<long, decimal> postedQtyByBomLine)
    {
        EnsureDraft(issue);

        var lineInputMap = command.Lines.ToDictionary(x => x.IssueLineId);
        var materialLabels = command.MaterialLabels;

        foreach (var line in lines)
        {
            if (!lineInputMap.TryGetValue(line.Id, out var lineInput))
            {
                continue;
            }

            line.IssuedQty = ResolveIssuedQty(line, lineInput, materialLabels);
            ValidateLineQty(line, line.IssuedQty, postedQtyByBomLine, materialLabels);
        }

        var activeLines = lines.Where(x => x.IssuedQty > 0).ToList();
        var serialByLine = BuildSerialMapFromLines(activeLines, lineInputMap, materialLabels);
        issue.Remark = command.Remark ?? string.Empty;
        return (activeLines, serialByLine);
    }

    /// <summary>应用过账数量到明细行并校验累计领料。</summary>
    public static (IReadOnlyList<WorkOrderIssueLine> ActiveLines, Dictionary<long, List<string>> SerialByLine) ApplyPostUpdate(
        WorkOrderIssue issue,
        IList<WorkOrderIssueLine> lines,
        WorkOrderIssuePostCommand command,
        IReadOnlyDictionary<long, decimal> postedQtyByBomLine,
        IReadOnlyDictionary<long, List<string>> savedSerialByLine)
    {
        EnsureDraft(issue);

        if (lines.Count == 0)
        {
            throw new WorkOrderIssueDomainException("领料明细为空");
        }

        var linePostMap = command.Lines.ToDictionary(x => x.IssueLineId);
        var materialLabels = command.MaterialLabels;

        foreach (var line in lines)
        {
            if (!linePostMap.TryGetValue(line.Id, out var linePost) || !linePost.IssuedQty.HasValue)
            {
                continue;
            }

            if (linePost.IssuedQty.Value < 0)
            {
                throw new WorkOrderIssueDomainException("领料数量不能为负数");
            }

            line.IssuedQty = linePost.IssuedQty.Value;
            ValidateLineQty(line, line.IssuedQty, postedQtyByBomLine, materialLabels);
        }

        var activeLines = lines.Where(x => x.IssuedQty > 0).ToList();
        if (activeLines.Count == 0)
        {
            throw new WorkOrderIssueDomainException("请至少录入一行领料数量");
        }

        foreach (var line in activeLines)
        {
            var postedQty = line.BomLineId.HasValue ? postedQtyByBomLine.GetValueOrDefault(line.BomLineId.Value, 0) : 0;
            if (postedQty + line.IssuedQty > line.RequiredQty)
            {
                var label = materialLabels.GetValueOrDefault(line.MaterialId)?.DisplayName ?? $"ID={line.MaterialId}";
                throw new WorkOrderIssueDomainException($"物料[{label}]累计领料将超过工单需求量");
            }
        }

        var serialMap = BuildSerialMapForPost(activeLines, linePostMap, savedSerialByLine, materialLabels);
        ValidateSerialCounts(activeLines, serialMap, materialLabels);
        return (activeLines, serialMap);
    }

    /// <summary>构建库存领料请求 DTO。</summary>
    public static MaterialIssueRequest BuildMaterialIssueRequest(
        WorkOrderIssue issue,
        IReadOnlyList<WorkOrderIssueLine> activeLines,
        IReadOnlyDictionary<long, List<string>> serialByLine,
        IReadOnlyDictionary<long, MaterialRef> materialLabels,
        string warehouseLabel) => new()
    {
        WarehouseId = issue.WarehouseId,
        WarehouseDisplayName = warehouseLabel,
        BizDocId = issue.Id,
        TransactionNoPrefix = issue.IssueNo,
        Lines = activeLines.Select(x => new MaterialIssueLineRequest
        {
            MaterialId = x.MaterialId,
            Qty = x.IssuedQty,
            BizDocLineId = x.Id,
            SerialNos = serialByLine.GetValueOrDefault(x.Id, []),
            MaterialDisplayName = materialLabels.GetValueOrDefault(x.MaterialId)?.DisplayName ?? $"ID={x.MaterialId}",
        }).ToList(),
    };

    /// <summary>构建草稿序列号实体（不含 InventorySerialId）。</summary>
    public static IReadOnlyList<WorkOrderIssueSerial> BuildDraftSerialEntities(
        long issueId,
        IReadOnlyList<WorkOrderIssueLine> activeLines,
        IReadOnlyDictionary<long, List<string>> serialByLine,
        IReadOnlyDictionary<long, MaterialRef> materialLabels)
    {
        var newSerials = new List<WorkOrderIssueSerial>();
        foreach (var line in activeLines)
        {
            if (materialLabels.GetValueOrDefault(line.MaterialId)?.IsSerialManaged != true)
            {
                continue;
            }

            if (!serialByLine.TryGetValue(line.Id, out var serialNos) || serialNos.Count == 0)
            {
                continue;
            }

            foreach (var serialNo in serialNos)
            {
                newSerials.Add(new WorkOrderIssueSerial
                {
                    Id = IdGenerater.GetNextId(),
                    WorkOrderIssueId = issueId,
                    WorkOrderIssueLineId = line.Id,
                    MaterialId = line.MaterialId,
                    SerialNo = serialNo,
                });
            }
        }

        return newSerials;
    }

    /// <summary>校验领料单处于草稿状态（可修改）。</summary>
    public static void EnsureDraft(WorkOrderIssue issue)
    {
        if (issue.Status != WorkOrderIssueStatuses.Draft)
        {
            throw new WorkOrderIssueDomainException("仅草稿领料单可修改");
        }
    }

    /// <summary>校验领料单处于草稿状态（可作废）。</summary>
    public static void EnsureDraftForCancel(WorkOrderIssue issue)
    {
        if (issue.Status != WorkOrderIssueStatuses.Draft)
        {
            throw new WorkOrderIssueDomainException("仅草稿领料单可作废");
        }
    }

    /// <summary>校验领料单处于草稿状态（可过账）。</summary>
    public static void EnsureDraftForPost(WorkOrderIssue issue)
    {
        if (issue.Status != WorkOrderIssueStatuses.Draft)
        {
            throw new WorkOrderIssueDomainException("仅草稿领料单可过账");
        }
    }

    /// <summary>序列号物料以 SN 数量作为领料数量。</summary>
    private static decimal ResolveIssuedQty(
        WorkOrderIssueLine line,
        WorkOrderIssueLineQtyItem lineInput,
        IReadOnlyDictionary<long, MaterialRef> materialLabels)
    {
        var issuedQty = lineInput.IssuedQty;
        if (materialLabels.GetValueOrDefault(line.MaterialId)?.IsSerialManaged == true)
        {
            var serialNos = NormalizeSerialNos(lineInput.SerialNos);
            issuedQty = serialNos.Count;
        }

        return issuedQty;
    }

    /// <summary>校验单行领料数量不超过可领余量。</summary>
    private static void ValidateLineQty(
        WorkOrderIssueLine line,
        decimal issuedQty,
        IReadOnlyDictionary<long, decimal> postedQtyByBomLine,
        IReadOnlyDictionary<long, MaterialRef> materialLabels)
    {
        if (issuedQty < 0)
        {
            throw new WorkOrderIssueDomainException("领料数量不能为负数");
        }

        var postedQty = line.BomLineId.HasValue ? postedQtyByBomLine.GetValueOrDefault(line.BomLineId.Value, 0) : 0;
        var remaining = line.RequiredQty - postedQty;
        if (issuedQty > remaining)
        {
            var label = materialLabels.GetValueOrDefault(line.MaterialId)?.DisplayName ?? $"ID={line.MaterialId}";
            throw new WorkOrderIssueDomainException($"物料[{label}]本次领料数量不能超过可领余量 {remaining}");
        }
    }

    /// <summary>校验序列号物料的 SN 数量与领料数量一致。</summary>
    private static void ValidateSerialCounts(
        IReadOnlyList<WorkOrderIssueLine> activeLines,
        IReadOnlyDictionary<long, List<string>> serialByLine,
        IReadOnlyDictionary<long, MaterialRef> materialLabels)
    {
        foreach (var line in activeLines)
        {
            if (materialLabels.GetValueOrDefault(line.MaterialId)?.IsSerialManaged != true)
            {
                continue;
            }

            var serialNos = serialByLine.GetValueOrDefault(line.Id, []);
            if (line.IssuedQty > 0 && serialNos.Count != (int)line.IssuedQty)
            {
                var label = materialLabels.GetValueOrDefault(line.MaterialId)?.Code ?? line.MaterialId.ToString();
                throw new WorkOrderIssueDomainException($"物料[{label}]序列号数量必须与领料数量一致");
            }
        }
    }

    /// <summary>从草稿更新输入构建行级序列号映射。</summary>
    private static Dictionary<long, List<string>> BuildSerialMapFromLines(
        IReadOnlyList<WorkOrderIssueLine> lines,
        IReadOnlyDictionary<long, WorkOrderIssueLineQtyItem> lineInputMap,
        IReadOnlyDictionary<long, MaterialRef> materialLabels)
    {
        var map = new Dictionary<long, List<string>>();
        foreach (var line in lines.Where(x => x.IssuedQty > 0))
        {
            if (materialLabels.GetValueOrDefault(line.MaterialId)?.IsSerialManaged != true)
            {
                continue;
            }

            if (!lineInputMap.TryGetValue(line.Id, out var lineInput))
            {
                continue;
            }

            map[line.Id] = NormalizeSerialNos(lineInput.SerialNos);
        }

        return map;
    }

    /// <summary>从过账输入或已保存草稿构建行级序列号映射。</summary>
    private static Dictionary<long, List<string>> BuildSerialMapForPost(
        IReadOnlyList<WorkOrderIssueLine> activeLines,
        IReadOnlyDictionary<long, WorkOrderIssueLinePostItem> linePostMap,
        IReadOnlyDictionary<long, List<string>> savedSerialByLine,
        IReadOnlyDictionary<long, MaterialRef> materialLabels)
    {
        var map = new Dictionary<long, List<string>>();
        foreach (var line in activeLines)
        {
            if (materialLabels.GetValueOrDefault(line.MaterialId)?.IsSerialManaged != true)
            {
                continue;
            }

            var serialNos = linePostMap.TryGetValue(line.Id, out var linePost) && linePost.SerialNos.Count > 0
                ? linePost.SerialNos
                : savedSerialByLine.GetValueOrDefault(line.Id, []);

            map[line.Id] = NormalizeSerialNos(serialNos);
        }

        return map;
    }

    /// <summary>去重并规范化序列号列表。</summary>
    private static List<string> NormalizeSerialNos(IReadOnlyList<string> serialNos) =>
        serialNos
            .Select(x => x.Trim())
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
}
