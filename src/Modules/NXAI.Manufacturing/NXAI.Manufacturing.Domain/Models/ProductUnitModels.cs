namespace NXAI.Manufacturing.Domain.Models;

public sealed class SerialBomBindLine
{
    public long BomLineId { get; init; }
    public long MaterialId { get; init; }
    public string DisplayName { get; init; } = string.Empty;
}

public sealed class AssemblySerialRef
{
    public long Id { get; init; }
    public long WorkOrderId { get; init; }
}

public sealed class ProductionInboundPrepResult
{
    public required Aggregates.WorkOrder WorkOrder { get; init; }
    public required IReadOnlyList<Aggregates.ProductUnit> Units { get; init; }

    public IReadOnlyList<string> ProductSerialNos =>
        Units.Select(x => x.ProductSn!).ToList();
}
