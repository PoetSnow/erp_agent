using NXAI.Customer.Domain.Aggregates;

namespace NXAI.Customer.Domain.Repositories;

/// <summary>
/// 调理推荐输出维度仓储。
/// </summary>
public interface IRegulationOutputChannelRepository
{
    Task<RegulationOutputChannel?> GetAsync(long id, CancellationToken cancellationToken = default);

    Task<RegulationOutputChannel?> GetForWriteAsync(long id, CancellationToken cancellationToken = default);

    Task<bool> ExistsByCodeAsync(string code, long? customerId, long? excludeId, CancellationToken cancellationToken = default);

    Task<bool> ExistsByItemTypeAsync(int itemType, long? customerId, long? excludeId, CancellationToken cancellationToken = default);

    Task<List<RegulationOutputChannel>> ListEnabledForCustomerAsync(long? customerId, CancellationToken cancellationToken = default);

    Task InsertAsync(RegulationOutputChannel entity, CancellationToken cancellationToken = default);

    Task UpdateAsync(RegulationOutputChannel entity, CancellationToken cancellationToken = default);

    Task DeleteAsync(long[] ids, CancellationToken cancellationToken = default);
}
