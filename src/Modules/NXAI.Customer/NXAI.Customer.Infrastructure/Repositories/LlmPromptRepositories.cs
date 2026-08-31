using NXAI.Customer.Domain.Aggregates;
using NXAI.Customer.Domain.Repositories;

namespace NXAI.Customer.Infrastructure.Repositories;

internal sealed class LlmPromptRepository(
    IEfBasicRepository<LlmPrompt> repo,
    IEfRepository<LlmPrompt> efRepo) : ILlmPromptRepository
{
    public Task<LlmPrompt?> GetAsync(long id, CancellationToken cancellationToken = default) =>
        repo.GetAsync(id, cancellationToken: cancellationToken);

    public Task<LlmPrompt?> GetForWriteAsync(long id, CancellationToken cancellationToken = default) =>
        repo.GetAsync(id, writeDb: true, cancellationToken: cancellationToken);

    public Task<LlmPrompt?> GetByCodeAsync(string code, CancellationToken cancellationToken = default) =>
        repo.Where(x => x.Code == code && !x.IsDeleted).FirstOrDefaultAsync(cancellationToken);

    public Task<bool> ExistsByCodeAsync(string code, long? excludeId, CancellationToken cancellationToken = default) =>
        repo.AnyAsync(
            x => x.Code == code && !x.IsDeleted && (!excludeId.HasValue || x.Id != excludeId),
            cancellationToken: cancellationToken);

    public Task<List<LlmPrompt>> ListEnabledAsync(CancellationToken cancellationToken = default) =>
        repo
            .Where(x => x.Status && !x.IsDeleted)
            .OrderBy(x => x.SortNo)
            .ThenByDescending(x => x.Id)
            .ToListAsync(cancellationToken);

    public Task InsertAsync(LlmPrompt entity, CancellationToken cancellationToken = default) =>
        repo.InsertAsync(entity, cancellationToken);

    public Task UpdateAsync(LlmPrompt entity, CancellationToken cancellationToken = default) =>
        repo.UpdateAsync(entity, cancellationToken);

    public Task DeleteAsync(long[] ids, CancellationToken cancellationToken = default) =>
        efRepo.ExecuteDeleteAsync(x => ids.Contains(x.Id), cancellationToken);
}

internal sealed class LlmPromptCustomerBindingRepository(
    IEfBasicRepository<LlmPromptCustomerBinding> repo) : ILlmPromptCustomerBindingRepository
{
    public Task<LlmPromptCustomerBinding?> GetForWriteAsync(long id, CancellationToken cancellationToken = default) =>
        repo.GetAsync(id, writeDb: true, cancellationToken: cancellationToken);

    public Task<LlmPromptCustomerBinding?> GetActiveByCustomerAsync(long customerId, CancellationToken cancellationToken = default)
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

    public Task InsertAsync(LlmPromptCustomerBinding entity, CancellationToken cancellationToken = default) =>
        repo.InsertAsync(entity, cancellationToken);

    public Task UpdateAsync(LlmPromptCustomerBinding entity, CancellationToken cancellationToken = default) =>
        repo.UpdateAsync(entity, cancellationToken);
}

internal sealed class LlmPromptQuery(
    IEfBasicRepository<LlmPrompt> promptRepo,
    IEfBasicRepository<LlmPromptCustomerBinding> bindingRepo) : ILlmPromptQuery
{
    public async Task<(List<LlmPrompt> Items, int Total)> SearchAsync(
        string? keywords,
        string? businessDomain,
        bool? status,
        int pageIndex,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var q = promptRepo.Where(x => !x.IsDeleted);
        if (!string.IsNullOrWhiteSpace(keywords))
        {
            var kw = keywords.Trim();
            q = q.Where(x => x.Code.Contains(kw) || x.Name.Contains(kw) || x.BusinessDomain.Contains(kw));
        }

        if (!string.IsNullOrWhiteSpace(businessDomain))
        {
            var domain = businessDomain.Trim();
            q = q.Where(x => x.BusinessDomain == domain);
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

    public async Task<(List<LlmPromptCustomerBinding> Items, int Total)> SearchBindingsAsync(
        long? customerId,
        long? promptId,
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

        if (promptId.HasValue)
        {
            q = q.Where(x => x.PromptId == promptId.Value);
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
