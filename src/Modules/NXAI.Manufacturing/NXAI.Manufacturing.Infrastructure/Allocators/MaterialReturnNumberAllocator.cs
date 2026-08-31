using NXAI.Manufacturing.Domain.Aggregates;
using NXAI.Manufacturing.Domain.Ports;
using NXAI.Manufacturing.Domain.ValueObjects;

namespace NXAI.Manufacturing.Infrastructure.Allocators;

/// <summary>
/// 按退料业务日统计当日已有单号数量并递增分配。
/// </summary>
/// <param name="materialReturnRepo">退料单 EF 仓储（用于 Count 当日前缀）。</param>
internal sealed class MaterialReturnNumberAllocator(IEfBasicRepository<MaterialReturn> materialReturnRepo)
    : IMaterialReturnNumberAllocator
{
    /// <inheritdoc />
    public async Task<MaterialReturnNumber> AllocateAsync(DateTime returnDate, CancellationToken cancellationToken = default)
    {
        var prefix = MaterialReturnNumber.BuildDatePrefix(returnDate);
        var todayCount = await materialReturnRepo.CountAsync(
            x => EF.Functions.Like(x.ReturnNo, $"{prefix}%"),
            cancellationToken: cancellationToken);

        return MaterialReturnNumber.Create(returnDate, todayCount + 1);
    }
}
