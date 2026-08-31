using NXAI.Manufacturing.Application.Coordination;
using NXAI.Manufacturing.Domain.Aggregates;
using NXAI.Manufacturing.Domain.Exceptions;
using NXAI.Manufacturing.Domain.Models;
using NXAI.Manufacturing.Domain.Queries;
using NXAI.Manufacturing.Domain.Repositories;
using NXAI.Manufacturing.Domain.Rules;

namespace NXAI.Manufacturing.Application.Services;

/// <summary>
/// 生产工单应用服务：Coordinator 校验引用 → 聚合根行为 → 仓储持久化。
/// </summary>
public sealed class WorkOrderService(
    IWorkOrderRepository workOrderRepository,
    IWorkOrderIssueRepository workOrderIssueRepository,
    IWorkOrderQuery workOrderQuery,
    IWorkOrderIssueQuery workOrderIssueQuery,
    ManufacturingReferenceCoordinator referenceCoordinator,
    ManufacturingIssueCoordinator issueCoordinator) : AbstractAppService, IWorkOrderService
{
    /// <inheritdoc />
    public async Task<ServiceResult<IdDto>> CreateAsync(WorkOrderCreationDto input)
    {
        input.TrimStringFields();
        try
        {
            await referenceCoordinator.ValidateWorkOrderReferencesAsync(
                input.FinishedProductId,
                input.BomId,
                input.IssueWarehouseId,
                input.ReceiptWarehouseId);

            var entity = WorkOrder.Create(MapCreationCommand(input), input.WorkOrderNo);
            await workOrderRepository.InsertAsync(entity);
            return new IdDto(entity.Id);
        }
        catch (WorkOrderDomainException ex)
        {
            return Problem(HttpStatusCode.BadRequest, ex.Message);
        }
    }

    /// <inheritdoc />
    public async Task<ServiceResult> UpdateAsync(long id, WorkOrderUpdationDto input)
    {
        input.TrimStringFields();
        try
        {
            await referenceCoordinator.ValidateWorkOrderReferencesAsync(
                input.FinishedProductId,
                input.BomId,
                input.IssueWarehouseId,
                input.ReceiptWarehouseId);

            var workOrder = await workOrderRepository.GetForWriteAsync(id)
                ?? throw new WorkOrderDomainException("工单不存在");

            workOrder.UpdateDraft(MapUpdateCommand(input));
            await workOrderRepository.UpdateAsync(workOrder);
            return ServiceResult();
        }
        catch (WorkOrderDomainException ex)
        {
            return Problem(HttpStatusCode.BadRequest, ex.Message);
        }
    }

    /// <inheritdoc />
    public async Task<ServiceResult> DeleteAsync(long[] ids)
    {
        try
        {
            await workOrderRepository.DeleteDraftsAsync(ids);
            return ServiceResult();
        }
        catch (WorkOrderDomainException ex)
        {
            return Problem(HttpStatusCode.BadRequest, ex.Message);
        }
    }

    /// <inheritdoc />
    public async Task<WorkOrderDto?> GetAsync(long id)
    {
        var entity = await workOrderRepository.GetAsync(id);
        return entity is null ? null : MapWorkOrder(entity);
    }

    /// <inheritdoc />
    public async Task<PageModelDto<WorkOrderDto>> GetPagedAsync(SearchPagedDto input)
    {
        input.TrimStringFields();
        var result = await workOrderQuery.SearchAsync(new WorkOrderSearchCriteria
        {
            Keywords = input.Keywords,
            Skip = input.SkipRows(),
            Take = input.PageSize,
        });

        if (result.Total == 0)
        {
            return new PageModelDto<WorkOrderDto>(input);
        }

        return new PageModelDto<WorkOrderDto>(input, result.Items.Select(MapWorkOrder).ToList(), result.Total);
    }

    /// <inheritdoc />
    public async Task<ServiceResult> ReleaseAsync(long id)
    {
        try
        {
            var workOrder = await workOrderRepository.GetForWriteAsync(id)
                ?? throw new WorkOrderDomainException("工单不存在");

            workOrder.Release();
            await workOrderRepository.UpdateAsync(workOrder);
            return ServiceResult();
        }
        catch (WorkOrderDomainException ex)
        {
            return Problem(HttpStatusCode.BadRequest, ex.Message);
        }
    }

    /// <inheritdoc />
    public async Task<ServiceResult> CancelAsync(long id)
    {
        try
        {
            var workOrder = await workOrderRepository.GetForWriteAsync(id)
                ?? throw new WorkOrderDomainException("工单不存在");

            var cancelContext = await workOrderRepository.GetCancelContextAsync(id);
            workOrder.Cancel(cancelContext);
            await workOrderIssueRepository.DeleteAllDraftsForWorkOrderAsync(id);
            await workOrderRepository.UpdateAsync(workOrder);
            return ServiceResult();
        }
        catch (WorkOrderDomainException ex)
        {
            return Problem(HttpStatusCode.BadRequest, ex.Message);
        }
    }

    /// <inheritdoc />
    public async Task<ServiceResult<IdDto>> CreateIssueAsync(WorkOrderIssueCreationDto input)
    {
        input.TrimStringFields();
        try
        {
            var workOrder = await workOrderRepository.GetForWriteAsync(input.WorkOrderId)
                ?? throw new WorkOrderIssueDomainException("工单不存在");

            workOrder.EnsureCanIssue();
            var hasDraft = await workOrderIssueRepository.HasDraftForWorkOrderAsync(workOrder.Id);
            var postedQtyByBomLine = await workOrderIssueRepository.GetPostedQtyByBomLineAsync(workOrder.Id);
            var bomLines = await referenceCoordinator.GetManufacturingBomLinesAsync(workOrder.BomId);

            WorkOrderIssueDraftResult result = WorkOrderIssue.CreateDraft(
                new WorkOrderIssueCreationCommand
                {
                    WorkOrderId = input.WorkOrderId,
                    IssueDate = input.IssueDate,
                    Remark = input.Remark,
                    BomLines = bomLines,
                },
                workOrder,
                postedQtyByBomLine,
                hasDraft);

            await workOrderIssueRepository.InsertGraphAsync(result.Issue, result.Lines);
            return new IdDto(result.Issue.Id);
        }
        catch (WorkOrderIssueDomainException ex)
        {
            return Problem(HttpStatusCode.BadRequest, ex.Message);
        }
    }

    /// <inheritdoc />
    public async Task<ServiceResult> UpdateIssueAsync(long issueId, WorkOrderIssueUpdationDto input)
    {
        input.TrimStringFields();
        try
        {
            var issue = await workOrderIssueRepository.GetForWriteAsync(issueId)
                ?? throw new WorkOrderIssueDomainException("领料单不存在");

            var lines = (await workOrderIssueRepository.GetLinesAsync(issueId, writeDb: true)).ToList();
            var materialIds = lines.Select(x => x.MaterialId).Distinct().ToList();
            var materialLabels = await referenceCoordinator.GetMaterialLabelsAsync(materialIds);
            var warehouseDisplayName = await referenceCoordinator.GetWarehouseDisplayNameAsync(issue.WarehouseId);
            var postedQtyByBomLine = await workOrderIssueRepository.GetPostedQtyByBomLineAsync(issue.WorkOrderId);

            var updateCommand = new WorkOrderIssueUpdateCommand
            {
                Remark = input.Remark,
                Lines = input.Lines.Select(x => new WorkOrderIssueLineQtyItem
                {
                    IssueLineId = x.IssueLineId,
                    IssuedQty = x.IssuedQty,
                    SerialNos = x.SerialNos,
                }).ToList(),
                MaterialLabels = materialLabels,
                WarehouseDisplayName = warehouseDisplayName,
            };

            var (activeLines, serialByLine) = issue.UpdateDraft(lines, updateCommand, postedQtyByBomLine);

            // 草稿仅落库数量/SN，不校验仓库库存与序列号可用性；过账时见 PostIssueAsync。
            var draftSerials = WorkOrderIssueRules.BuildDraftSerialEntities(
                issue.Id, activeLines, serialByLine, materialLabels);

            await workOrderIssueRepository.UpdateGraphAsync(issue, lines);
            await workOrderIssueRepository.ReplaceDraftSerialsAsync(issueId, draftSerials);
            return ServiceResult();
        }
        catch (WorkOrderIssueDomainException ex)
        {
            return Problem(HttpStatusCode.BadRequest, ex.Message);
        }
    }

    /// <inheritdoc />
    public async Task<ServiceResult> CancelIssueAsync(long issueId)
    {
        try
        {
            var issue = await workOrderIssueRepository.GetForWriteAsync(issueId)
                ?? throw new WorkOrderIssueDomainException("领料单不存在");

            issue.CancelDraft();
            await workOrderIssueRepository.DeleteGraphAsync(issueId);
            return ServiceResult();
        }
        catch (WorkOrderIssueDomainException ex)
        {
            return Problem(HttpStatusCode.BadRequest, ex.Message);
        }
    }

    /// <inheritdoc />
    public async Task<ServiceResult> PostIssueAsync(long issueId, WorkOrderIssuePostDto? input = null)
    {
        input?.TrimStringFields();
        try
        {
            var issue = await workOrderIssueRepository.GetForWriteAsync(issueId)
                ?? throw new WorkOrderIssueDomainException("领料单不存在");

            var lines = (await workOrderIssueRepository.GetLinesAsync(issueId, writeDb: true)).ToList();
            var materialIds = lines.Select(x => x.MaterialId).Distinct().ToList();
            var materialLabels = await referenceCoordinator.GetMaterialLabelsAsync(materialIds);
            var warehouseDisplayName = await referenceCoordinator.GetWarehouseDisplayNameAsync(issue.WarehouseId);
            var postedQtyByBomLine = await workOrderIssueRepository.GetPostedQtyByBomLineAsync(issue.WorkOrderId);
            var savedSerialByLine = await workOrderIssueRepository.GetSerialMapByLineAsync(issueId);

            var postCommand = new WorkOrderIssuePostCommand
            {
                Lines = (input?.Lines ?? []).Select(x => new WorkOrderIssueLinePostItem
                {
                    IssueLineId = x.IssueLineId,
                    IssuedQty = x.IssuedQty,
                    SerialNos = x.SerialNos,
                }).ToList(),
                MaterialLabels = materialLabels,
                WarehouseDisplayName = warehouseDisplayName,
            };

            var (activeLines, serialMap) = issue.PreparePost(lines, postCommand, postedQtyByBomLine, savedSerialByLine);
            await issueCoordinator.ValidateIssueInventoryAsync(
                issue, activeLines, serialMap, materialLabels, warehouseDisplayName);
            await issueCoordinator.PostIssueInventoryAsync(
                issue, activeLines, serialMap, materialLabels, warehouseDisplayName);

            issue.MarkPosted();
            await workOrderIssueRepository.UpdateGraphAsync(issue, lines);

            foreach (var line in activeLines)
            {
                if (materialLabels.GetValueOrDefault(line.MaterialId)?.IsSerialManaged != true)
                {
                    continue;
                }

                var serialNos = serialMap.GetValueOrDefault(line.Id, []);
                var postedSerials = await issueCoordinator.BuildPostedSerialEntitiesAsync(
                    issue, line, serialNos);
                await workOrderIssueRepository.ReplaceLineSerialsAsync(issue.Id, line.Id, postedSerials);
            }

            var workOrder = await workOrderRepository.GetForWriteAsync(issue.WorkOrderId)
                ?? throw new WorkOrderIssueDomainException("工单不存在");
            workOrder.MarkInProgress();
            await workOrderRepository.UpdateAsync(workOrder);
            return ServiceResult();
        }
        catch (WorkOrderIssueDomainException ex)
        {
            return Problem(HttpStatusCode.BadRequest, ex.Message, title: "领料失败");
        }
    }

    /// <inheritdoc />
    public async Task<PageModelDto<WorkOrderIssueDto>> GetIssuesPagedAsync(WorkOrderIssueSearchDto input)
    {
        input.TrimStringFields();
        var result = await workOrderIssueQuery.SearchAsync(new WorkOrderIssueSearchCriteria
        {
            Status = input.Status,
            WorkOrderId = input.WorkOrderId,
            Keywords = input.Keywords,
            Skip = input.SkipRows(),
            Take = input.PageSize,
        });

        if (result.Total == 0)
        {
            return new PageModelDto<WorkOrderIssueDto>(input);
        }

        var workOrderIds = result.Items.Select(x => x.WorkOrderId).Distinct().ToList();
        var workOrders = await workOrderRepository.GetByIdsAsync(workOrderIds);
        var workOrderMap = workOrders.ToDictionary(x => x.Id, x => x.WorkOrderNo);

        return new PageModelDto<WorkOrderIssueDto>(input, result.Items.Select(x => new WorkOrderIssueDto
        {
            Id = x.Id,
            IssueNo = x.IssueNo,
            WorkOrderId = x.WorkOrderId,
            WorkOrderNo = workOrderMap.GetValueOrDefault(x.WorkOrderId, string.Empty),
            Status = x.Status,
            WarehouseId = x.WarehouseId,
            IssueDate = x.IssueDate,
            PostedTime = x.PostedTime,
            Remark = x.Remark,
            Lines = [],
        }).ToList(), result.Total);
    }

    /// <inheritdoc />
    public async Task<WorkOrderIssueDto?> GetIssueAsync(long issueId)
    {
        var issue = await workOrderIssueRepository.GetForWriteAsync(issueId);
        if (issue is null)
        {
            return null;
        }

        var workOrder = await workOrderRepository.GetForWriteAsync(issue.WorkOrderId);
        var lines = await workOrderIssueRepository.GetLinesAsync(issueId, writeDb: true);
        var postedByBomLine = await workOrderIssueRepository.GetPostedQtyByBomLineAsync(issue.WorkOrderId);
        var serials = await workOrderIssueRepository.GetSerialsAsync(issueId);
        var serialByLine = serials
            .Where(x => x.WorkOrderIssueLineId.HasValue)
            .GroupBy(x => x.WorkOrderIssueLineId!.Value)
            .ToDictionary(g => g.Key, g => g.Select(x => x.SerialNo).ToList());

        return new WorkOrderIssueDto
        {
            Id = issue.Id,
            IssueNo = issue.IssueNo,
            WorkOrderId = issue.WorkOrderId,
            WorkOrderNo = workOrder?.WorkOrderNo ?? string.Empty,
            Status = issue.Status,
            WarehouseId = issue.WarehouseId,
            IssueDate = issue.IssueDate,
            PostedTime = issue.PostedTime,
            Remark = issue.Remark,
            Lines = lines.Select(x =>
            {
                var postedQty = x.BomLineId.HasValue ? postedByBomLine.GetValueOrDefault(x.BomLineId.Value, 0) : 0;
                return new WorkOrderIssueLineDto
                {
                    Id = x.Id,
                    LineNo = x.LineNo,
                    MaterialId = x.MaterialId,
                    BomLineId = x.BomLineId,
                    RequiredQty = x.RequiredQty,
                    PostedQty = postedQty,
                    RemainingQty = x.RequiredQty - postedQty,
                    IssuedQty = x.IssuedQty,
                    UomId = x.UomId,
                    SerialNos = serialByLine.GetValueOrDefault(x.Id, []),
                };
            }).ToList(),
        };
    }

    /// <inheritdoc />
    public async Task<WorkOrderReceiptDto?> GetReceiptAsync(long receiptId)
    {
        var receipt = await workOrderRepository.GetReceiptAsync(receiptId);
        return receipt is null
            ? null
            : new WorkOrderReceiptDto
            {
                Id = receipt.Id,
                ReceiptNo = receipt.ReceiptNo,
                WorkOrderId = receipt.WorkOrderId,
                WarehouseId = receipt.WarehouseId,
                ReceiptQty = receipt.ReceiptQty,
                ReceiptDate = receipt.ReceiptDate,
                StockInboundId = receipt.StockInboundId,
                Status = receipt.Status,
                PostedTime = receipt.PostedTime,
                Remark = receipt.Remark,
            };
    }

    /// <summary>创建工单 API DTO → 领域命令。</summary>
    private static WorkOrderCreationCommand MapCreationCommand(WorkOrderCreationDto input) => new()
    {
        WorkOrderNo = input.WorkOrderNo,
        FinishedProductId = input.FinishedProductId,
        BomId = input.BomId,
        PlannedQty = input.PlannedQty,
        IssueWarehouseId = input.IssueWarehouseId,
        ReceiptWarehouseId = input.ReceiptWarehouseId,
        PlannedStartDate = input.PlannedStartDate,
        PlannedEndDate = input.PlannedEndDate,
        Remark = input.Remark,
    };

    /// <summary>更新工单 API DTO → 领域命令。</summary>
    private static WorkOrderUpdateCommand MapUpdateCommand(WorkOrderUpdationDto input) => new()
    {
        WorkOrderNo = input.WorkOrderNo,
        FinishedProductId = input.FinishedProductId,
        BomId = input.BomId,
        PlannedQty = input.PlannedQty,
        IssueWarehouseId = input.IssueWarehouseId,
        ReceiptWarehouseId = input.ReceiptWarehouseId,
        PlannedStartDate = input.PlannedStartDate,
        PlannedEndDate = input.PlannedEndDate,
        Remark = input.Remark,
    };

    /// <summary>工单聚合 → 列表/详情 DTO。</summary>
    private static WorkOrderDto MapWorkOrder(WorkOrder entity) => new()
    {
        Id = entity.Id,
        WorkOrderNo = entity.WorkOrderNo,
        Status = entity.Status,
        FinishedProductId = entity.FinishedProductId,
        BomId = entity.BomId,
        PlannedQty = entity.PlannedQty,
        CompletedQty = entity.CompletedQty,
        IssueWarehouseId = entity.IssueWarehouseId,
        ReceiptWarehouseId = entity.ReceiptWarehouseId,
        PlannedStartDate = entity.PlannedStartDate,
        PlannedEndDate = entity.PlannedEndDate,
        ActualStartTime = entity.ActualStartTime,
        ActualEndTime = entity.ActualEndTime,
        Remark = entity.Remark,
    };
}
