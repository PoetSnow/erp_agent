namespace NXAI.Sales.Domain.Models;

public sealed class ServiceRegionRef
{
    public long Id { get; init; }
    public string Code { get; init; } = string.Empty;
    public bool Status { get; init; }
}

public sealed class ProductRef
{
    public long Id { get; init; }
    public string Code { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public bool Status { get; init; }
    public bool IsSaleable { get; init; }
    public bool IsStockable { get; init; }
    public bool IsSerialManaged { get; init; }
}

public sealed class UnitRef
{
    public long Id { get; init; }
    public string Symbol { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
}

public sealed class SalesKitBomHeaderRef
{
    public long Id { get; init; }
    public int BomType { get; init; }
    public string Code { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Version { get; init; } = string.Empty;
    public bool Status { get; init; }
}

public sealed class SalesKitBomLineRef
{
    public long BomLineId { get; init; }
    public long ProductId { get; init; }
    public decimal Qty { get; init; }
    public long UomId { get; init; }
}

public sealed class ResolvedSalesKitContext
{
    public long SalesKitBomId { get; init; }
    public decimal KitQty { get; init; }
    public SalesKitBomHeaderSnapshot Header { get; init; } = null!;
    public IReadOnlyList<ResolvedSalesKitLineContext> Lines { get; init; } = [];
}

public sealed class ResolvedSalesKitLineContext
{
    public long BomLineId { get; init; }
    public long ProductId { get; init; }
    public decimal Qty { get; init; }
    public long UomId { get; init; }
    public SalesOrderLineSnapshotInfo LineSnapshot { get; init; } = null!;
}
