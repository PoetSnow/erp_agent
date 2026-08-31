using NXAI.Customer.Domain.Aggregates;
using NXAI.Customer.Domain.Repositories;

namespace NXAI.Customer.Infrastructure.Repositories;

internal sealed class LlmProfileRepository(
    IEfBasicRepository<LlmProfile> repo,
    IEfRepository<LlmProfile> efRepo) : ILlmProfileRepository
{
    public Task<LlmProfile?> GetAsync(long id, CancellationToken cancellationToken = default) =>
        repo.GetAsync(id, cancellationToken: cancellationToken);

    public Task<LlmProfile?> GetForWriteAsync(long id, CancellationToken cancellationToken = default) =>
        repo.GetAsync(id, writeDb: true, cancellationToken: cancellationToken);

    public Task<LlmProfile?> GetByCodeAsync(string code, CancellationToken cancellationToken = default) =>
        repo.Where(x => x.Code == code && !x.IsDeleted).FirstOrDefaultAsync(cancellationToken);

    public Task<bool> ExistsByCodeAsync(string code, long? excludeId, CancellationToken cancellationToken = default) =>
        repo.AnyAsync(
            x => x.Code == code && !x.IsDeleted && (!excludeId.HasValue || x.Id != excludeId),
            cancellationToken: cancellationToken);

    public Task<List<LlmProfile>> ListEnabledAsync(CancellationToken cancellationToken = default) =>
        repo
            .Where(x => x.Status && !x.IsDeleted)
            .OrderBy(x => x.SortNo)
            .ThenByDescending(x => x.Id)
            .ToListAsync(cancellationToken);

    public Task InsertAsync(LlmProfile entity, CancellationToken cancellationToken = default) =>
        repo.InsertAsync(entity, cancellationToken);

    public Task UpdateAsync(LlmProfile entity, CancellationToken cancellationToken = default) =>
        repo.UpdateAsync(entity, cancellationToken);

    public Task DeleteAsync(long[] ids, CancellationToken cancellationToken = default) =>
        efRepo.ExecuteDeleteAsync(x => ids.Contains(x.Id), cancellationToken);
}

internal sealed class LlmPlatformConfigRepository(
    IEfBasicRepository<LlmPlatformConfig> repo) : ILlmPlatformConfigRepository
{
    public async Task<LlmPlatformConfig> GetOrCreateAsync(CancellationToken cancellationToken = default)
    {
        var existing = await repo.GetAsync(1L, cancellationToken: cancellationToken);
        if (existing is not null)
        {
            return existing;
        }

        var created = new LlmPlatformConfig { Id = 1 };
        await repo.InsertAsync(created, cancellationToken);
        return created;
    }

    public Task UpdateAsync(LlmPlatformConfig entity, CancellationToken cancellationToken = default) =>
        repo.UpdateAsync(entity, cancellationToken);
}

internal sealed class LlmCustomerBindingRepository(
    IEfBasicRepository<LlmCustomerBinding> repo) : ILlmCustomerBindingRepository
{
    public Task<LlmCustomerBinding?> GetForWriteAsync(long id, CancellationToken cancellationToken = default) =>
        repo.GetAsync(id, writeDb: true, cancellationToken: cancellationToken);

    public Task<LlmCustomerBinding?> GetActiveByCustomerAsync(long customerId, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        return repo
            .Where(x => x.CustomerId == customerId
                        && x.Status == 1
                        && (x.ExpireAt == null || x.ExpireAt > now))
            .OrderByDescending(x => x.EffectiveFrom)
            .ThenByDescending(x => x.Id)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public Task InsertAsync(LlmCustomerBinding entity, CancellationToken cancellationToken = default) =>
        repo.InsertAsync(entity, cancellationToken);

    public Task UpdateAsync(LlmCustomerBinding entity, CancellationToken cancellationToken = default) =>
        repo.UpdateAsync(entity, cancellationToken);
}

internal sealed class LlmProfileQuery(IEfBasicRepository<LlmProfile> profileRepo, IEfBasicRepository<LlmCustomerBinding> bindingRepo)
    : ILlmProfileQuery
{
    public async Task<(List<LlmProfile> Items, int Total)> SearchAsync(
        string? keywords,
        bool? status,
        int pageIndex,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var q = profileRepo.Where(x => !x.IsDeleted);
        if (!string.IsNullOrWhiteSpace(keywords))
        {
            var kw = keywords.Trim();
            q = q.Where(x => x.Code.Contains(kw) || x.Name.Contains(kw) || x.ModelName.Contains(kw));
        }

        if (status.HasValue)
        {
            q = q.Where(x => x.Status == status.Value);
        }

        var total = await q.CountAsync(cancellationToken);
        var items = await q
            .OrderBy(x => x.SortNo)
            .ThenByDescending(x => x.Id)
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
        return (items, total);
    }

    public async Task<(List<LlmCustomerBinding> Items, int Total)> SearchBindingsAsync(
        long? customerId,
        long? profileId,
        int? status,
        int pageIndex,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var q = bindingRepo.Where(x => true);
        if (customerId.HasValue)
        {
            q = q.Where(x => x.CustomerId == customerId.Value);
        }

        if (profileId.HasValue)
        {
            q = q.Where(x => x.ProfileId == profileId.Value);
        }

        if (status.HasValue)
        {
            q = q.Where(x => x.Status == status.Value);
        }

        var total = await q.CountAsync(cancellationToken);
        var items = await q
            .OrderByDescending(x => x.CreateTime)
            .ThenByDescending(x => x.Id)
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
        return (items, total);
    }
}
