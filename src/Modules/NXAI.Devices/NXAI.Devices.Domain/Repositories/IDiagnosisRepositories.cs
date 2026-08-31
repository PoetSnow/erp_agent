using NXAI.Devices.Domain.Aggregates;

namespace NXAI.Devices.Domain.Repositories;

public interface ITongueDiagnosisRepository
{
    Task<TongueDiagnosis?> GetAsync(long id, CancellationToken cancellationToken = default);
    Task<TongueDiagnosis?> GetForWriteAsync(long id, CancellationToken cancellationToken = default);
    Task InsertAsync(TongueDiagnosis entity, CancellationToken cancellationToken = default);
    Task UpdateAsync(TongueDiagnosis entity, CancellationToken cancellationToken = default);
}

public interface IFaceDiagnosisRepository
{
    Task<FaceDiagnosis?> GetAsync(long id, CancellationToken cancellationToken = default);
    Task<FaceDiagnosis?> GetForWriteAsync(long id, CancellationToken cancellationToken = default);
    Task InsertAsync(FaceDiagnosis entity, CancellationToken cancellationToken = default);
    Task UpdateAsync(FaceDiagnosis entity, CancellationToken cancellationToken = default);
    Task ReplaceSubjectsAsync(long faceId, IReadOnlyList<FaceDiagnosisSubject> subjects, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<FaceDiagnosisSubject>> ListSubjectsAsync(long faceId, CancellationToken cancellationToken = default);
}

public interface IPulseDiagnosisRepository
{
    Task<PulseDiagnosis?> GetAsync(long id, CancellationToken cancellationToken = default);
    Task<PulseDiagnosis?> GetForWriteAsync(long id, CancellationToken cancellationToken = default);
    Task InsertAsync(PulseDiagnosis entity, CancellationToken cancellationToken = default);
    Task UpdateAsync(PulseDiagnosis entity, CancellationToken cancellationToken = default);
}

public interface IDiagnosisRouteRepository
{
    Task<DiagnosisRoute?> GetByRouteIdAsync(long routeId, CancellationToken cancellationToken = default);
    Task InsertAsync(DiagnosisRoute entity, CancellationToken cancellationToken = default);
    Task UpdateAsync(DiagnosisRoute entity, CancellationToken cancellationToken = default);
}