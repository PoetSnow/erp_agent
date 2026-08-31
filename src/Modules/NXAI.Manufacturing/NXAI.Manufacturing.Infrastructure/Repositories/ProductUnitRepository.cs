using NXAI.Manufacturing.Domain.Aggregates;
using NXAI.Manufacturing.Domain.Entities;
using NXAI.Manufacturing.Domain.Repositories;

namespace NXAI.Manufacturing.Infrastructure.Repositories;

/// <summary>生产 Unit 聚合仓储 EF 实现。</summary>
internal sealed class ProductUnitRepository(
    IEfBasicRepository<ProductUnit> productUnitRepo,
    IEfBasicRepository<ProductUnitComponent> componentRepo,
    IEfBasicRepository<ProductUnitTest> testRepo) : IProductUnitRepository
{
    /// <inheritdoc />
    public Task<ProductUnit?> GetAsync(long id, CancellationToken cancellationToken = default) =>
        productUnitRepo.GetAsync(id, cancellationToken: cancellationToken);

    /// <inheritdoc />
    public Task<ProductUnit?> GetForWriteAsync(long id, CancellationToken cancellationToken = default) =>
        productUnitRepo.GetAsync(id, writeDb: true, cancellationToken: cancellationToken);

    /// <inheritdoc />
    public async Task<IReadOnlyList<ProductUnit>> GetByIdsForWriteAsync(
        IReadOnlyCollection<long> ids,
        CancellationToken cancellationToken = default)
    {
        if (ids.Count == 0)
        {
            return [];
        }

        return await productUnitRepo
            .Where(x => ids.Contains(x.Id), writeDb: true, noTracking: false)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<ProductUnitComponent>> GetActiveComponentsByUnitIdsAsync(
        IReadOnlyCollection<long> unitIds,
        CancellationToken cancellationToken = default)
    {
        if (unitIds.Count == 0)
        {
            return [];
        }

        return await componentRepo
            .Where(x => unitIds.Contains(x.ProductUnitId) && x.IsActive)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<long>> GetActiveBoundBomLineIdsAsync(
        long productUnitId,
        CancellationToken cancellationToken = default) =>
        await componentRepo
            .Where(x => x.ProductUnitId == productUnitId && x.IsActive && x.BomLineId.HasValue, writeDb: true)
            .Select(x => x.BomLineId!.Value)
            .Distinct()
            .ToListAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<IReadOnlyList<ProductUnitComponent>> GetActiveComponentsByBomLineIdsAsync(
        long productUnitId,
        IReadOnlyCollection<long> bomLineIds,
        CancellationToken cancellationToken = default)
    {
        if (bomLineIds.Count == 0)
        {
            return [];
        }

        return await componentRepo
            .Where(
                x => x.ProductUnitId == productUnitId && x.BomLineId.HasValue && bomLineIds.Contains(x.BomLineId.Value) && x.IsActive,
                writeDb: true,
                noTracking: false)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public Task<int> CountTestsAsync(long productUnitId, CancellationToken cancellationToken = default) =>
        testRepo.CountAsync(x => x.ProductUnitId == productUnitId, writeDb: true, cancellationToken: cancellationToken);

    /// <inheritdoc />
    public Task InsertAsync(ProductUnit unit, CancellationToken cancellationToken = default) =>
        productUnitRepo.InsertAsync(unit, cancellationToken);

    /// <inheritdoc />
    public Task UpdateAsync(ProductUnit unit, CancellationToken cancellationToken = default) =>
        productUnitRepo.UpdateAsync(unit, cancellationToken);

    /// <inheritdoc />
    public Task UpdateRangeAsync(IReadOnlyList<ProductUnit> units, CancellationToken cancellationToken = default) =>
        productUnitRepo.UpdateRangeAsync(units.ToList(), cancellationToken);

    /// <inheritdoc />
    public Task InsertTestAsync(ProductUnitTest test, CancellationToken cancellationToken = default) =>
        testRepo.InsertAsync(test, cancellationToken);

    /// <inheritdoc />
    public async Task ReplaceActiveComponentsAsync(
        IReadOnlyList<ProductUnitComponent> toDeactivate,
        IReadOnlyList<ProductUnitComponent> toInsert,
        CancellationToken cancellationToken = default)
    {
        if (toDeactivate.Count > 0)
        {
            await componentRepo.UpdateRangeAsync(toDeactivate.ToList(), cancellationToken);
        }

        if (toInsert.Count > 0)
        {
            await componentRepo.InsertRangeAsync(toInsert.ToList(), cancellationToken);
        }
    }
}
