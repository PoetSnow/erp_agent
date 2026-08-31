using NXAI.Manufacturing.Domain.Aggregates;
using NXAI.Manufacturing.Domain.Constants;
using NXAI.Manufacturing.Domain.Entities;
using NXAI.Manufacturing.Domain.Repositories;

namespace NXAI.Manufacturing.Infrastructure.Repositories;

/// <summary>领料单聚合仓储 EF 实现。</summary>
internal sealed class WorkOrderIssueRepository(
    IEfBasicRepository<WorkOrderIssue> issueRepo,
    IEfBasicRepository<WorkOrderIssueLine> issueLineRepo,
    IEfBasicRepository<WorkOrderIssueSerial> issueSerialRepo) : IWorkOrderIssueRepository
{
    /// <inheritdoc />
    public Task<WorkOrderIssue?> GetAsync(long id, CancellationToken cancellationToken = default) =>
        issueRepo.GetAsync(id, cancellationToken: cancellationToken);

    /// <inheritdoc />
    public Task<WorkOrderIssue?> GetForWriteAsync(long id, CancellationToken cancellationToken = default) =>
        issueRepo.GetAsync(id, writeDb: true, cancellationToken: cancellationToken);

    /// <inheritdoc />
    public async Task<IReadOnlyList<WorkOrderIssueLine>> GetLinesAsync(
        long issueId,
        bool writeDb = false,
        CancellationToken cancellationToken = default) =>
        await issueLineRepo
            .Where(x => x.WorkOrderIssueId == issueId, writeDb: writeDb, noTracking: !writeDb)
            .OrderBy(x => x.LineNo)
            .ToListAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<IReadOnlyList<WorkOrderIssueSerial>> GetSerialsAsync(
        long issueId,
        CancellationToken cancellationToken = default) =>
        await issueSerialRepo
            .Where(x => x.WorkOrderIssueId == issueId)
            .ToListAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<IReadOnlyDictionary<long, List<string>>> GetSerialMapByLineAsync(
        long issueId,
        CancellationToken cancellationToken = default)
    {
        var serials = await GetSerialsAsync(issueId, cancellationToken);
        return serials
            .Where(x => x.WorkOrderIssueLineId.HasValue)
            .GroupBy(x => x.WorkOrderIssueLineId!.Value)
            .ToDictionary(g => g.Key, g => g.Select(x => x.SerialNo).ToList());
    }

    /// <inheritdoc />
    public Task<bool> HasDraftForWorkOrderAsync(long workOrderId, CancellationToken cancellationToken = default) =>
        issueRepo.AnyAsync(
            x => x.WorkOrderId == workOrderId && x.Status == WorkOrderIssueStatuses.Draft,
            writeDb: true,
            cancellationToken: cancellationToken);

    /// <inheritdoc />
    public async Task<IReadOnlyDictionary<long, decimal>> GetPostedQtyByBomLineAsync(
        long workOrderId,
        CancellationToken cancellationToken = default)
    {
        var postedIssueIds = await issueRepo
            .Where(x => x.WorkOrderId == workOrderId && x.Status == WorkOrderIssueStatuses.Posted, writeDb: true)
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);

        if (postedIssueIds.Count == 0)
        {
            return new Dictionary<long, decimal>();
        }

        var lines = await issueLineRepo
            .Where(x => postedIssueIds.Contains(x.WorkOrderIssueId) && x.BomLineId.HasValue, writeDb: true)
            .ToListAsync(cancellationToken);

        return lines
            .GroupBy(x => x.BomLineId!.Value)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.IssuedQty));
    }

    /// <inheritdoc />
    public async Task InsertGraphAsync(
        WorkOrderIssue issue,
        IReadOnlyList<WorkOrderIssueLine> lines,
        CancellationToken cancellationToken = default)
    {
        await issueRepo.InsertAsync(issue, cancellationToken);
        foreach (var line in lines)
        {
            await issueLineRepo.InsertAsync(line, cancellationToken);
        }
    }

    /// <inheritdoc />
    public async Task UpdateGraphAsync(
        WorkOrderIssue issue,
        IReadOnlyList<WorkOrderIssueLine> lines,
        CancellationToken cancellationToken = default)
    {
        await issueRepo.UpdateAsync(issue, cancellationToken);
        foreach (var line in lines)
        {
            await issueLineRepo.UpdateAsync(line, cancellationToken);
        }
    }

    /// <inheritdoc />
    public async Task ReplaceDraftSerialsAsync(
        long issueId,
        IReadOnlyList<WorkOrderIssueSerial> serials,
        CancellationToken cancellationToken = default)
    {
        var existing = await issueSerialRepo
            .Where(x => x.WorkOrderIssueId == issueId, writeDb: true)
            .ToListAsync(cancellationToken);
        if (existing.Count > 0)
        {
            await issueSerialRepo.RemoveRangeAsync(existing, cancellationToken);
        }

        if (serials.Count > 0)
        {
            await issueSerialRepo.InsertRangeAsync(serials.ToList(), cancellationToken);
        }
    }

    /// <inheritdoc />
    public async Task ReplaceLineSerialsAsync(
        long issueId,
        long lineId,
        IReadOnlyList<WorkOrderIssueSerial> serials,
        CancellationToken cancellationToken = default)
    {
        var existing = await issueSerialRepo
            .Where(x => x.WorkOrderIssueId == issueId && x.WorkOrderIssueLineId == lineId, writeDb: true)
            .ToListAsync(cancellationToken);
        if (existing.Count > 0)
        {
            await issueSerialRepo.RemoveRangeAsync(existing, cancellationToken);
        }

        if (serials.Count > 0)
        {
            await issueSerialRepo.InsertRangeAsync(serials.ToList(), cancellationToken);
        }
    }

    /// <inheritdoc />
    public async Task DeleteGraphAsync(long issueId, CancellationToken cancellationToken = default)
    {
        var serials = await issueSerialRepo
            .Where(x => x.WorkOrderIssueId == issueId, writeDb: true)
            .ToListAsync(cancellationToken);
        if (serials.Count > 0)
        {
            await issueSerialRepo.RemoveRangeAsync(serials, cancellationToken);
        }

        var lines = await issueLineRepo
            .Where(x => x.WorkOrderIssueId == issueId, writeDb: true)
            .ToListAsync(cancellationToken);
        if (lines.Count > 0)
        {
            await issueLineRepo.RemoveRangeAsync(lines, cancellationToken);
        }

        var issue = await issueRepo.GetAsync(issueId, writeDb: true, cancellationToken: cancellationToken);
        if (issue is not null)
        {
            await issueRepo.RemoveAsync(issue, cancellationToken);
        }
    }

    /// <inheritdoc />
    public async Task DeleteAllDraftsForWorkOrderAsync(long workOrderId, CancellationToken cancellationToken = default)
    {
        var draftIssues = await issueRepo
            .Where(x => x.WorkOrderId == workOrderId && x.Status == WorkOrderIssueStatuses.Draft, writeDb: true)
            .ToListAsync(cancellationToken);

        foreach (var issue in draftIssues)
        {
            await DeleteGraphAsync(issue.Id, cancellationToken);
        }
    }
}
