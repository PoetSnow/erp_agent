using NXAI.Devices.Domain.Aggregates;
using NXAI.Devices.Domain.Repositories;
using System.Linq.Expressions;

namespace NXAI.Devices.Infrastructure.Repositories;

internal sealed class PatientRepository(IEfBasicRepository<Patient> repo) : IPatientRepository
{
    public Task<Patient?> GetAsync(long id, CancellationToken cancellationToken = default) =>
        repo.GetAsync(id, cancellationToken: cancellationToken);

    public Task InsertAsync(Patient entity, CancellationToken cancellationToken = default) =>
        repo.InsertAsync(entity, cancellationToken);

    public async Task<(IReadOnlyList<Patient> Items, int Total)> SearchAsync(
        long deviceId,
        string? keywords,
        int skip,
        int take,
        CancellationToken cancellationToken = default)
    {
        var whereExpr = BuildPredicate(deviceId, keywords);
        var total = await repo.CountAsync(whereExpr, cancellationToken: cancellationToken);
        if (total == 0)
        {
            return ([], 0);
        }

        var items = await repo
            .Where(whereExpr)
            .OrderByDescending(x => x.Id)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);

        return (items, total);
    }

    private static Expression<Func<Patient, bool>> BuildPredicate(long deviceId, string? keywords)
    {
        Expression<Func<Patient, bool>> expr = x => x.DeviceId == deviceId;

        if (!string.IsNullOrWhiteSpace(keywords))
        {
            var term = keywords.Trim();
            expr = expr.And(x => EF.Functions.Like(x.PatientName, $"%{term}%"));
        }

        return expr;
    }
}
