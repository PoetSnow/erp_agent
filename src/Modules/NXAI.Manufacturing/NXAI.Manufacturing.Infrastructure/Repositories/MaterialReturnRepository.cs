using NXAI.Manufacturing.Domain.Aggregates;
using NXAI.Manufacturing.Domain.Entities;
using NXAI.Manufacturing.Domain.Repositories;

namespace NXAI.Manufacturing.Infrastructure.Repositories;

/// <summary>
/// <see cref="IMaterialReturnRepository"/> 的 EF 实现。
/// </summary>
/// <param name="returnRepo">退料单头仓储。</param>
/// <param name="serialRepo">退料序列号仓储。</param>
internal sealed class MaterialReturnRepository(
    IEfBasicRepository<MaterialReturn> returnRepo,
    IEfBasicRepository<MaterialReturnSerial> serialRepo) : IMaterialReturnRepository
{
    /// <inheritdoc />
    public Task<MaterialReturn?> GetForWriteWithLinesAsync(long id, CancellationToken cancellationToken = default) =>
        returnRepo.GetAsync(id, navigationPropertyPath: x => x.Lines, writeDb: true, cancellationToken: cancellationToken);

    /// <inheritdoc />
    public Task<MaterialReturn?> GetWithLinesAsync(long id, CancellationToken cancellationToken = default) =>
        returnRepo.GetAsync(id, navigationPropertyPath: x => x.Lines, cancellationToken: cancellationToken);

    /// <inheritdoc />
    public Task InsertAsync(MaterialReturn materialReturn, CancellationToken cancellationToken = default) =>
        returnRepo.InsertAsync(materialReturn, cancellationToken);

    /// <inheritdoc />
    public Task UpdateAsync(MaterialReturn materialReturn, CancellationToken cancellationToken = default) =>
        returnRepo.UpdateAsync(materialReturn, cancellationToken);

    /// <inheritdoc />
    public async Task<IReadOnlyList<MaterialReturnSerial>> GetSerialsByReturnIdAsync(
        long materialReturnId,
        CancellationToken cancellationToken = default) =>
        await serialRepo.Where(x => x.MaterialReturnId == materialReturnId).ToListAsync(cancellationToken);
}
