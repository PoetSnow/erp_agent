using NXAI.Devices.Domain.Aggregates;

namespace NXAI.Devices.Domain.Repositories;

public interface IPatientRepository
{
    Task<Patient?> GetAsync(long id, CancellationToken cancellationToken = default);

    Task InsertAsync(Patient entity, CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<Patient> Items, int Total)> SearchAsync(
        long deviceId,
        string? keywords,
        int skip,
        int take,
        CancellationToken cancellationToken = default);
}
