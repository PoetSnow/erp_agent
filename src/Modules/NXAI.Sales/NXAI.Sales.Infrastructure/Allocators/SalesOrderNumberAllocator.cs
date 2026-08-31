using NXAI.Sales.Domain.Aggregates;
using NXAI.Sales.Domain.Ports;
using NXAI.Sales.Domain.ValueObjects;

namespace NXAI.Sales.Infrastructure.Allocators;

internal sealed class SalesOrderNumberAllocator(IEfBasicRepository<SalesOrder> repo) : ISalesOrderNumberAllocator
{
    /// <inheritdoc />
    public async Task<SalesOrderNumber> AllocateAsync(DateTime orderDate, CancellationToken cancellationToken = default)
    {
        var prefix = SalesOrderNumber.BuildDatePrefix(orderDate);
        var todayCount = await repo.CountAsync(
            x => EF.Functions.Like(x.OrderNo, $"{prefix}%"),
            cancellationToken: cancellationToken);
        return SalesOrderNumber.Create(orderDate, todayCount + 1);
    }
}
