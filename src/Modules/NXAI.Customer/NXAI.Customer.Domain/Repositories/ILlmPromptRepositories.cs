using NXAI.Customer.Domain.Aggregates;

namespace NXAI.Customer.Domain.Repositories;

public interface ILlmPromptRepository
{
    Task<LlmPrompt?> GetAsync(long id, CancellationToken cancellationToken = default);
    Task<LlmPrompt?> GetForWriteAsync(long id, CancellationToken cancellationToken = default);
    Task<LlmPrompt?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);
    Task<bool> ExistsByCodeAsync(string code, long? excludeId, CancellationToken cancellationToken = default);
    Task<List<LlmPrompt>> ListEnabledAsync(CancellationToken cancellationToken = default);
    Task InsertAsync(LlmPrompt entity, CancellationToken cancellationToken = default);
    Task UpdateAsync(LlmPrompt entity, CancellationToken cancellationToken = default);
    Task DeleteAsync(long[] ids, CancellationToken cancellationToken = default);
}

public interface ILlmPromptCustomerBindingRepository
{
    Task<LlmPromptCustomerBinding?> GetForWriteAsync(long id, CancellationToken cancellationToken = default);
    Task<LlmPromptCustomerBinding?> GetActiveByCustomerAsync(long customerId, CancellationToken cancellationToken = default);
    Task InsertAsync(LlmPromptCustomerBinding entity, CancellationToken cancellationToken = default);
    Task UpdateAsync(LlmPromptCustomerBinding entity, CancellationToken cancellationToken = default);
}

public interface ILlmPromptQuery
{
    Task<(List<LlmPrompt> Items, int Total)> SearchAsync(
        string? keywords,
        string? businessDomain,
        bool? status,
        int pageIndex,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<(List<LlmPromptCustomerBinding> Items, int Total)> SearchBindingsAsync(
        long? customerId,
        long? promptId,
        int? status,
        int pageIndex,
        int pageSize,
        CancellationToken cancellationToken = default);
}
