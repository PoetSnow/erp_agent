namespace NXAI.Sales.Domain.Models;

public sealed class SalesOrderLineSnapshotInfo
{
    public string ProductCode { get; init; } = string.Empty;
    public string ProductName { get; init; } = string.Empty;
    public string UomSymbol { get; init; } = string.Empty;
    public string UomName { get; init; } = string.Empty;
}

public sealed class SalesKitBomHeaderSnapshot
{
    public long Id { get; init; }
    public string Code { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Version { get; init; } = string.Empty;
}

public sealed class SalesKitBomLineSnapshot
{
    public long BomLineId { get; init; }
    public long ProductId { get; init; }
    public decimal Qty { get; init; }
    public long UomId { get; init; }
}
