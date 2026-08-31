using NXAI.Customer.Domain.Aggregates;
using NXAI.Customer.Domain.Repositories;

namespace NXAI.Customer.Infrastructure.Repositories;

internal sealed class DiagnosisMatchDimensionRepository(
    IEfBasicRepository<DiagnosisMatchDimension> repo,
    IEfRepository<DiagnosisMatchDimension> efRepo) : IDiagnosisMatchDimensionRepository
{
    /// <inheritdoc />
    public Task<DiagnosisMatchDimension?> GetAsync(long id, CancellationToken cancellationToken = default) =>
        repo.GetAsync(id, cancellationToken: cancellationToken);

    /// <inheritdoc />
    public Task<DiagnosisMatchDimension?> GetForWriteAsync(long id, CancellationToken cancellationToken = default) =>
        repo.GetAsync(id, writeDb: true, cancellationToken: cancellationToken);

    /// <inheritdoc />
    public Task<bool> ExistsByCodeAsync(string code, long? excludeId, CancellationToken cancellationToken = default) =>
        excludeId.HasValue
            ? repo.AnyAsync(x => x.Code == code && x.Id != excludeId, cancellationToken: cancellationToken)
            : repo.AnyAsync(x => x.Code == code, cancellationToken: cancellationToken);

    /// <inheritdoc />
    public Task<bool> ExistsByModalityAndDictCodeAsync(string modality, string dictCode, long? excludeId, CancellationToken cancellationToken = default) =>
        excludeId.HasValue
            ? repo.AnyAsync(x => x.Modality == modality && x.DictCode == dictCode && x.Id != excludeId, cancellationToken: cancellationToken)
            : repo.AnyAsync(x => x.Modality == modality && x.DictCode == dictCode, cancellationToken: cancellationToken);

    /// <inheritdoc />
    public Task<List<DiagnosisMatchDimension>> ListByDictCodeAsync(string dictCode, CancellationToken cancellationToken = default) =>
        repo.Where(x => x.DictCode == dictCode && !x.IsDeleted)
            .OrderBy(x => x.SortNo)
            .ThenBy(x => x.Id)
            .ToListAsync(cancellationToken);

    /// <inheritdoc />
    public Task InsertAsync(DiagnosisMatchDimension entity, CancellationToken cancellationToken = default) =>
        repo.InsertAsync(entity, cancellationToken);

    /// <inheritdoc />
    public Task UpdateAsync(DiagnosisMatchDimension entity, CancellationToken cancellationToken = default) =>
        repo.UpdateAsync(entity, cancellationToken);

    /// <inheritdoc />
    public Task DeleteAsync(long[] ids, CancellationToken cancellationToken = default) =>
        efRepo.ExecuteDeleteAsync(x => ids.Contains(x.Id), cancellationToken);
}
