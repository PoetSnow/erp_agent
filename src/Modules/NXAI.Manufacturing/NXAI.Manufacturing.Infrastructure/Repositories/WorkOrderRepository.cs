using NXAI.Manufacturing.Domain.Aggregates;
using NXAI.Manufacturing.Domain.Constants;
using NXAI.Manufacturing.Domain.Entities;
using NXAI.Manufacturing.Domain.Models;
using NXAI.Manufacturing.Domain.Repositories;

namespace NXAI.Manufacturing.Infrastructure.Repositories;

/// <summary>生产工单聚合仓储 EF 实现。</summary>
internal sealed class WorkOrderRepository(
    IEfBasicRepository<WorkOrder> workOrderRepo,
    IEfBasicRepository<WorkOrderReceipt> receiptRepo,
    IEfBasicRepository<WorkOrderIssue> issueRepo,
    IEfBasicRepository<ProductUnit> productUnitRepo) : IWorkOrderRepository
{
    /// <inheritdoc />
    public Task<WorkOrder?> GetAsync(long id, CancellationToken cancellationToken = default) =>
        workOrderRepo.GetAsync(id, cancellationToken: cancellationToken);

    /// <inheritdoc />
    public Task<WorkOrder?> GetForWriteAsync(long id, CancellationToken cancellationToken = default) =>
        workOrderRepo.GetAsync(id, writeDb: true, cancellationToken: cancellationToken);

    /// <inheritdoc />
    public async Task<IReadOnlyList<WorkOrder>> GetByIdsAsync(
        IReadOnlyCollection<long> ids,
        CancellationToken cancellationToken = default)
    {
        if (ids.Count == 0)
        {
            return [];
        }

        return await workOrderRepo
            .Where(x => ids.Contains(x.Id))
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public Task<WorkOrderReceipt?> GetReceiptAsync(long receiptId, CancellationToken cancellationToken = default) =>
        receiptRepo.GetAsync(receiptId, cancellationToken: cancellationToken);

    /// <inheritdoc />
    public Task InsertAsync(WorkOrder workOrder, CancellationToken cancellationToken = default) =>
        workOrderRepo.InsertAsync(workOrder, cancellationToken);

    /// <inheritdoc />
    public Task UpdateAsync(WorkOrder workOrder, CancellationToken cancellationToken = default) =>
        workOrderRepo.UpdateAsync(workOrder, cancellationToken);

    /// <inheritdoc />
    public async Task DeleteDraftsAsync(IReadOnlyCollection<long> ids, CancellationToken cancellationToken = default)
    {
        if (ids.Count == 0)
        {
            return;
        }

        var drafts = await workOrderRepo
            .Where(x => ids.Contains(x.Id) && x.Status == WorkOrderStatuses.Draft, writeDb: true)
            .ToListAsync(cancellationToken);

        if (drafts.Count > 0)
        {
            await workOrderRepo.RemoveRangeAsync(drafts, cancellationToken);
        }
    }

    /// <inheritdoc />
    public async Task<WorkOrderCancelContext> GetCancelContextAsync(
        long workOrderId,
        CancellationToken cancellationToken = default)
    {
        var hasPostedIssues = await issueRepo.AnyAsync(
            x => x.WorkOrderId == workOrderId && x.Status == WorkOrderIssueStatuses.Posted,
            writeDb: true,
            cancellationToken: cancellationToken);

        var hasPostedReceipts = await receiptRepo.AnyAsync(
            x => x.WorkOrderId == workOrderId && x.Status == WorkOrderReceiptStatuses.Posted,
            writeDb: true,
            cancellationToken: cancellationToken);

        var hasProductUnits = await productUnitRepo.AnyAsync(
            x => x.WorkOrderId == workOrderId && !x.IsDeleted,
            writeDb: true,
            cancellationToken: cancellationToken);

        return new WorkOrderCancelContext
        {
            HasPostedIssues = hasPostedIssues,
            HasPostedReceipts = hasPostedReceipts,
            HasProductUnits = hasProductUnits,
        };
    }
}
