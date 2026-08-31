using NXAI.Devices.Domain.Aggregates;
using NXAI.Devices.Domain.Repositories;
using NXAI.Infra.Repository;

namespace NXAI.Devices.Infrastructure.Repositories;

internal sealed class TongueDiagnosisRepository(IEfBasicRepository<TongueDiagnosis> repo) : ITongueDiagnosisRepository
{
    public Task<TongueDiagnosis?> GetAsync(long id, CancellationToken cancellationToken = default) =>
        repo.GetAsync(id, cancellationToken: cancellationToken);

    public Task<TongueDiagnosis?> GetForWriteAsync(long id, CancellationToken cancellationToken = default) =>
        repo.GetAsync(id, writeDb: true, cancellationToken: cancellationToken);

    public Task InsertAsync(TongueDiagnosis entity, CancellationToken cancellationToken = default) =>
        repo.InsertAsync(entity, cancellationToken);

    public Task UpdateAsync(TongueDiagnosis entity, CancellationToken cancellationToken = default) =>
        repo.UpdateAsync(entity, cancellationToken);
}

internal sealed class FaceDiagnosisRepository(
    IEfBasicRepository<FaceDiagnosis> repo,
    IEfBasicRepository<FaceDiagnosisSubject> subjectRepo) : IFaceDiagnosisRepository
{
    public Task<FaceDiagnosis?> GetAsync(long id, CancellationToken cancellationToken = default) =>
        repo.GetAsync(id, cancellationToken: cancellationToken);

    public Task<FaceDiagnosis?> GetForWriteAsync(long id, CancellationToken cancellationToken = default) =>
        repo.GetAsync(id, writeDb: true, cancellationToken: cancellationToken);

    public Task InsertAsync(FaceDiagnosis entity, CancellationToken cancellationToken = default) =>
        repo.InsertAsync(entity, cancellationToken);

    public Task UpdateAsync(FaceDiagnosis entity, CancellationToken cancellationToken = default) =>
        repo.UpdateAsync(entity, cancellationToken);

    public async Task ReplaceSubjectsAsync(
        long faceId,
        IReadOnlyList<FaceDiagnosisSubject> subjects,
        CancellationToken cancellationToken = default)
    {
        var existing = await subjectRepo
            .Where(x => x.FaceId == faceId, writeDb: true, noTracking: false)
            .ToListAsync(cancellationToken);
        if (existing.Count > 0)
        {
            await subjectRepo.RemoveRangeAsync(existing, cancellationToken);
        }
        foreach (var subject in subjects)
        {
            await subjectRepo.InsertAsync(subject, cancellationToken);
        }
    }

    public async Task<IReadOnlyList<FaceDiagnosisSubject>> ListSubjectsAsync(
        long faceId,
        CancellationToken cancellationToken = default) =>
        await subjectRepo
            .Where(x => x.FaceId == faceId)
            .OrderBy(x => x.SortOrder)
            .ToListAsync(cancellationToken);
}

internal sealed class PulseDiagnosisRepository(IEfBasicRepository<PulseDiagnosis> repo) : IPulseDiagnosisRepository
{
    public Task<PulseDiagnosis?> GetAsync(long id, CancellationToken cancellationToken = default) =>
        repo.GetAsync(id, cancellationToken: cancellationToken);

    public Task<PulseDiagnosis?> GetForWriteAsync(long id, CancellationToken cancellationToken = default) =>
        repo.GetAsync(id, writeDb: true, cancellationToken: cancellationToken);

    public Task InsertAsync(PulseDiagnosis entity, CancellationToken cancellationToken = default) =>
        repo.InsertAsync(entity, cancellationToken);

    public Task UpdateAsync(PulseDiagnosis entity, CancellationToken cancellationToken = default) =>
        repo.UpdateAsync(entity, cancellationToken);
}

internal sealed class DiagnosisRouteRepository(IEfBasicRepository<DiagnosisRoute> repo) : IDiagnosisRouteRepository
{
    public Task<DiagnosisRoute?> GetByRouteIdAsync(long routeId, CancellationToken cancellationToken = default) =>
        repo.GetAsync(routeId, cancellationToken: cancellationToken);

    public Task InsertAsync(DiagnosisRoute entity, CancellationToken cancellationToken = default) =>
        repo.InsertAsync(entity, cancellationToken);

    public Task UpdateAsync(DiagnosisRoute entity, CancellationToken cancellationToken = default) =>
        repo.UpdateAsync(entity, cancellationToken);
}
