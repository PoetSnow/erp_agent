using NXAI.Customer.Domain.Aggregates;

namespace NXAI.Customer.Domain.Repositories;
public interface IRegulationEntitlementSkuRepository
{
    Task<RegulationEntitlementSku?> GetAsync(long id, CancellationToken cancellationToken = default);
    Task<RegulationEntitlementSku?> GetForWriteAsync(long id, CancellationToken cancellationToken = default);
    Task<bool> ExistsByCodeAsync(string code, long? excludeId, CancellationToken cancellationToken = default);
    Task<List<RegulationEntitlementSku>> ListEnabledByScopeAsync(int skuScope, CancellationToken cancellationToken = default);
    Task InsertAsync(RegulationEntitlementSku entity, CancellationToken cancellationToken = default);
    Task UpdateAsync(RegulationEntitlementSku entity, CancellationToken cancellationToken = default);
    Task DeleteAsync(long[] ids, CancellationToken cancellationToken = default);
}

public interface IRegulationEntitlementOrderRepository
{
    Task<RegulationEntitlementOrder?> GetAsync(long id, CancellationToken cancellationToken = default);
    Task<int> CountByOrderNoPrefixAsync(string prefix, CancellationToken cancellationToken = default);
    Task InsertAsync(RegulationEntitlementOrder entity, CancellationToken cancellationToken = default);
    Task<List<RegulationEntitlementOrderLine>> ListLinesByOrderIdAsync(long orderId, CancellationToken cancellationToken = default);
    Task InsertLineAsync(RegulationEntitlementOrderLine entity, CancellationToken cancellationToken = default);
}

public interface IRegulationEntitlementGrantRepository
{
    Task<RegulationEntitlementGrant?> GetForWriteAsync(long id, CancellationToken cancellationToken = default);
    Task<List<RegulationEntitlementGrant>> ListActiveByCustomerAsync(long customerId, CancellationToken cancellationToken = default);
    Task<List<RegulationEntitlementGrant>> ListByOrderIdAsync(long orderId, CancellationToken cancellationToken = default);
    Task<RegulationEntitlementGrant?> FindLatestActiveByCustomerAndSkuAsync(long customerId, long skuId, CancellationToken cancellationToken = default);
    Task RevokeAllActiveByCustomerAsync(long customerId, CancellationToken cancellationToken = default);
    Task InsertAsync(RegulationEntitlementGrant entity, CancellationToken cancellationToken = default);
    Task UpdateAsync(RegulationEntitlementGrant entity, CancellationToken cancellationToken = default);
}
