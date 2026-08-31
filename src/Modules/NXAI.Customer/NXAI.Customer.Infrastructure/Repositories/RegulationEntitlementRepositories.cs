using NXAI.Customer.Domain.Aggregates;
using NXAI.Customer.Domain.Repositories;

namespace NXAI.Customer.Infrastructure.Repositories;

internal sealed class RegulationEntitlementSkuRepository(
    IEfBasicRepository<RegulationEntitlementSku> repo,
    IEfRepository<RegulationEntitlementSku> efRepo) : IRegulationEntitlementSkuRepository
{
    public Task<RegulationEntitlementSku?> GetAsync(long id, CancellationToken cancellationToken = default) =>
        repo.GetAsync(id, cancellationToken: cancellationToken);

    public Task<RegulationEntitlementSku?> GetForWriteAsync(long id, CancellationToken cancellationToken = default) =>
        repo.GetAsync(id, writeDb: true, cancellationToken: cancellationToken);

    public Task<bool> ExistsByCodeAsync(string code, long? excludeId, CancellationToken cancellationToken = default) =>
        repo.AnyAsync(
            x => x.Code == code && !x.IsDeleted && (!excludeId.HasValue || x.Id != excludeId),
            cancellationToken: cancellationToken);

    public Task<List<RegulationEntitlementSku>> ListEnabledByScopeAsync(int skuScope, CancellationToken cancellationToken = default) =>
        repo
            .Where(x => x.Status && !x.IsDeleted && x.SkuScope == skuScope)
            .OrderBy(x => x.SortNo)
            .ThenByDescending(x => x.Id)
            .ToListAsync(cancellationToken);

    public Task InsertAsync(RegulationEntitlementSku entity, CancellationToken cancellationToken = default) =>
        repo.InsertAsync(entity, cancellationToken);

    public Task UpdateAsync(RegulationEntitlementSku entity, CancellationToken cancellationToken = default) =>
        repo.UpdateAsync(entity, cancellationToken);

    public Task DeleteAsync(long[] ids, CancellationToken cancellationToken = default) =>
        efRepo.ExecuteDeleteAsync(x => ids.Contains(x.Id), cancellationToken);
}

internal sealed class RegulationEntitlementOrderRepository(
    IEfBasicRepository<RegulationEntitlementOrder> orderRepo,
    IEfBasicRepository<RegulationEntitlementOrderLine> lineRepo) : IRegulationEntitlementOrderRepository
{
    public Task<RegulationEntitlementOrder?> GetAsync(long id, CancellationToken cancellationToken = default) =>
        orderRepo.GetAsync(id, cancellationToken: cancellationToken);

    public Task<int> CountByOrderNoPrefixAsync(string prefix, CancellationToken cancellationToken = default) =>
        orderRepo.CountAsync(x => EF.Functions.Like(x.OrderNo, $"{prefix}%"), cancellationToken: cancellationToken);

    public Task InsertAsync(RegulationEntitlementOrder entity, CancellationToken cancellationToken = default) =>
        orderRepo.InsertAsync(entity, cancellationToken);

    public Task<List<RegulationEntitlementOrderLine>> ListLinesByOrderIdAsync(long orderId, CancellationToken cancellationToken = default) =>
        lineRepo
            .Where(x => x.OrderId == orderId)
            .OrderBy(x => x.Id)
            .ToListAsync(cancellationToken);

    public Task InsertLineAsync(RegulationEntitlementOrderLine entity, CancellationToken cancellationToken = default) =>
        lineRepo.InsertAsync(entity, cancellationToken);
}

internal sealed class RegulationEntitlementGrantRepository(
    IEfBasicRepository<RegulationEntitlementGrant> repo) : IRegulationEntitlementGrantRepository
{
    public Task<RegulationEntitlementGrant?> GetForWriteAsync(long id, CancellationToken cancellationToken = default) =>
        repo.GetAsync(id, writeDb: true, cancellationToken: cancellationToken);

    public Task<List<RegulationEntitlementGrant>> ListByOrderIdAsync(long orderId, CancellationToken cancellationToken = default) =>
        repo
            .Where(x => x.OrderId == orderId)
            .OrderByDescending(x => x.CreateTime)
            .ToListAsync(cancellationToken);

    public Task<List<RegulationEntitlementGrant>> ListActiveByCustomerAsync(long customerId, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        return repo
            .Where(x => x.CustomerId == customerId
                        && x.Status == 1
                        && (x.ExpireAt == null || x.ExpireAt > now))
            .OrderByDescending(x => x.ExpireAt)
            .ThenByDescending(x => x.Id)
            .ToListAsync(cancellationToken);
    }

    public Task<RegulationEntitlementGrant?> FindLatestActiveByCustomerAndSkuAsync(
        long customerId,
        long skuId,
        CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        return repo
            .Where(x => x.CustomerId == customerId
                        && x.SkuId == skuId
                        && x.Status == 1
                        && (x.ExpireAt == null || x.ExpireAt > now))
            .OrderByDescending(x => x.ExpireAt)
            .ThenByDescending(x => x.Id)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task RevokeAllActiveByCustomerAsync(long customerId, CancellationToken cancellationToken = default)
    {
        var items = await repo
            .Where(x => x.CustomerId == customerId && x.Status == 1)
            .ToListAsync(cancellationToken);

        foreach (var item in items)
        {
            item.Status = 3;
            await repo.UpdateAsync(item, cancellationToken);
        }
    }

    public Task InsertAsync(RegulationEntitlementGrant entity, CancellationToken cancellationToken = default) =>
        repo.InsertAsync(entity, cancellationToken);

    public Task UpdateAsync(RegulationEntitlementGrant entity, CancellationToken cancellationToken = default) =>
        repo.UpdateAsync(entity, cancellationToken);
}
