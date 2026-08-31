using NXAI.Customer.Domain.Aggregates;
using NXAI.Customer.Domain.Repositories;

namespace NXAI.Customer.Infrastructure.Repositories;

internal sealed class DiagnosisMatchDimensionItemRepository(
    IEfBasicRepository<DiagnosisMatchDimensionItem> repo,
    IEfRepository<DiagnosisMatchDimensionItem> efRepo) : IDiagnosisMatchDimensionItemRepository
{
    /// <inheritdoc />
    public Task<DiagnosisMatchDimensionItem?> GetAsync(long id, CancellationToken cancellationToken = default) =>
        repo.GetAsync(id, cancellationToken: cancellationToken);

    /// <inheritdoc />
    public Task<DiagnosisMatchDimensionItem?> GetForWriteAsync(long id, CancellationToken cancellationToken = default) =>
        repo.GetAsync(id, writeDb: true, cancellationToken: cancellationToken);

    /// <inheritdoc />
    public Task<bool> ExistsByCodeAsync(string code, long? excludeId, CancellationToken cancellationToken = default) =>
        excludeId.HasValue
            ? repo.AnyAsync(x => x.Code == code && x.Id != excludeId, cancellationToken: cancellationToken)
            : repo.AnyAsync(x => x.Code == code, cancellationToken: cancellationToken);

    /// <inheritdoc />
    public Task<List<DiagnosisMatchDimensionItem>> ListByMatchDimensionIdAsync(long matchDimensionId, CancellationToken cancellationToken = default) =>
        repo.Where(x => x.MatchDimensionId == matchDimensionId && !x.IsDeleted)
            .OrderBy(x => x.SortNo)
            .ThenBy(x => x.Id)
            .ToListAsync(cancellationToken);

    /// <inheritdoc />
    public Task InsertAsync(DiagnosisMatchDimensionItem entity, CancellationToken cancellationToken = default) =>
        repo.InsertAsync(entity, cancellationToken);

    /// <inheritdoc />
    public Task UpdateAsync(DiagnosisMatchDimensionItem entity, CancellationToken cancellationToken = default) =>
        repo.UpdateAsync(entity, cancellationToken);

    /// <inheritdoc />
    public Task DeleteAsync(long[] ids, CancellationToken cancellationToken = default) =>
        efRepo.ExecuteDeleteAsync(x => ids.Contains(x.Id), cancellationToken);
}
