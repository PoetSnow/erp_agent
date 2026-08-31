using NXAI.Infra.IdGenerater.Yitter;
using NXAI.Manufacturing.Domain.Aggregates;
using NXAI.Manufacturing.Domain.Entities;
using NXAI.Manufacturing.Domain.Models;
using NXAI.Manufacturing.Domain.Ports;
using NXAI.Manufacturing.Domain.Rules;

namespace NXAI.Manufacturing.Application.Coordination;

/// <summary>
/// 领料跨域协调：库存 Port 校验与过账副作用（读校验 + 写 Port）。
/// </summary>
public sealed class ManufacturingIssueCoordinator(IManufacturingInventoryPort inventoryPort)
{
    /// <summary>校验领料库存与序列号可用性（仅过账前调用）。</summary>
    public async Task ValidateIssueInventoryAsync(
        WorkOrderIssue issue,
        IReadOnlyList<WorkOrderIssueLine> activeLines,
        IReadOnlyDictionary<long, List<string>> serialByLine,
        IReadOnlyDictionary<long, MaterialRef> materialLabels,
        string warehouseDisplayName,
        CancellationToken cancellationToken = default)
    {
        if (activeLines.Count == 0)
        {
            return;
        }

        var request = WorkOrderIssueRules.BuildMaterialIssueRequest(
            issue, activeLines, serialByLine, materialLabels, warehouseDisplayName);
        await inventoryPort.ValidateIssueMaterialsAsync(request, cancellationToken);

        foreach (var line in activeLines)
        {
            if (!serialByLine.TryGetValue(line.Id, out var serialNos) || serialNos.Count == 0)
            {
                continue;
            }

            if (serialNos.Count != (int)line.IssuedQty)
            {
                var label = materialLabels.GetValueOrDefault(line.MaterialId)?.Code ?? line.MaterialId.ToString();
                throw new Domain.Exceptions.WorkOrderIssueDomainException($"物料[{label}]序列号数量必须与领料数量一致");
            }

            await inventoryPort.ValidateMaterialSerialsForIssueAsync(
                issue.WarehouseId,
                line.MaterialId,
                serialNos,
                cancellationToken);
        }
    }

    /// <summary>过账领料至库存并登记工单序列号。</summary>
    public async Task PostIssueInventoryAsync(
        WorkOrderIssue issue,
        IReadOnlyList<WorkOrderIssueLine> activeLines,
        IReadOnlyDictionary<long, List<string>> serialByLine,
        IReadOnlyDictionary<long, MaterialRef> materialLabels,
        string warehouseDisplayName,
        CancellationToken cancellationToken = default)
    {
        var request = WorkOrderIssueRules.BuildMaterialIssueRequest(
            issue, activeLines, serialByLine, materialLabels, warehouseDisplayName);
        await inventoryPort.IssueMaterialsAsync(request, cancellationToken);

        foreach (var line in activeLines)
        {
            if (materialLabels.GetValueOrDefault(line.MaterialId)?.IsSerialManaged != true)
            {
                continue;
            }

            var serialNos = serialByLine.GetValueOrDefault(line.Id, []);
            if (serialNos.Count != (int)line.IssuedQty)
            {
                var label = materialLabels.GetValueOrDefault(line.MaterialId)?.Code ?? line.MaterialId.ToString();
                throw new Domain.Exceptions.WorkOrderIssueDomainException($"物料[{label}]序列号数量必须与领料数量一致");
            }

            await inventoryPort.IssueMaterialSerialsToWorkOrderAsync(
                issue.WorkOrderId,
                issue.WarehouseId,
                line.MaterialId,
                serialNos,
                cancellationToken);
        }
    }

    /// <summary>解析过账序列号并构建带 InventorySerialId 的实体。</summary>
    public async Task<IReadOnlyList<WorkOrderIssueSerial>> BuildPostedSerialEntitiesAsync(
        WorkOrderIssue issue,
        WorkOrderIssueLine line,
        IReadOnlyList<string> serialNos,
        CancellationToken cancellationToken = default)
    {
        var entities = new List<WorkOrderIssueSerial>();
        foreach (var serialNo in serialNos.Select(x => x.Trim()))
        {
            var inventorySerial = await inventoryPort.GetMaterialSerialAsync(line.MaterialId, serialNo, cancellationToken);
            entities.Add(new WorkOrderIssueSerial
            {
                Id = IdGenerater.GetNextId(),
                WorkOrderIssueId = issue.Id,
                WorkOrderIssueLineId = line.Id,
                MaterialId = line.MaterialId,
                SerialNo = serialNo,
                InventorySerialId = inventorySerial.Id,
            });
        }

        return entities;
    }
}
