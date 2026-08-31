using NXAI.Customer.Domain.Aggregates;

namespace NXAI.Customer.Domain.Repositories;

public interface ILlmProfileRepository
{
    Task<LlmProfile?> GetAsync(long id, CancellationToken cancellationToken = default);
    Task<LlmProfile?> GetForWriteAsync(long id, CancellationToken cancellationToken = default);
    Task<LlmProfile?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);
    Task<bool> ExistsByCodeAsync(string code, long? excludeId, CancellationToken cancellationToken = default);
    Task<List<LlmProfile>> ListEnabledAsync(CancellationToken cancellationToken = default);
    Task InsertAsync(LlmProfile entity, CancellationToken cancellationToken = default);
    Task UpdateAsync(LlmProfile entity, CancellationToken cancellationToken = default);
    Task DeleteAsync(long[] ids, CancellationToken cancellationToken = default);
}

public interface ILlmPlatformConfigRepository
{
    Task<LlmPlatformConfig> GetOrCreateAsync(CancellationToken cancellationToken = default);
    Task UpdateAsync(LlmPlatformConfig entity, CancellationToken cancellationToken = default);
}

public interface ILlmCustomerBindingRepository
{
    Task<LlmCustomerBinding?> GetForWriteAsync(long id, CancellationToken cancellationToken = default);
    Task<LlmCustomerBinding?> GetActiveByCustomerAsync(long customerId, CancellationToken cancellationToken = default);
    Task InsertAsync(LlmCustomerBinding entity, CancellationToken cancellationToken = default);
    Task UpdateAsync(LlmCustomerBinding entity, CancellationToken cancellationToken = default);
}

public interface ILlmProfileQuery
{
    Task<(List<LlmProfile> Items, int Total)> SearchAsync(string? keywords, bool? status, int pageIndex, int pageSize, CancellationToken cancellationToken = default);
    Task<(List<LlmCustomerBinding> Items, int Total)> SearchBindingsAsync(long? customerId, long? profileId, int? status, int pageIndex, int pageSize, CancellationToken cancellationToken = default);
}
