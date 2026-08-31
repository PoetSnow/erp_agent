namespace NXAI.SupplyChain.Domain.Models;

public sealed class SupplierRef
{
    public long Id { get; init; }
    public string Code { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
}

public sealed class MaterialRef
{
    public long MaterialId { get; init; }
    public string Code { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public bool IsPurchasable { get; init; }
    public bool Status { get; init; }
    public bool IsSerialManaged { get; init; }
}

public sealed class ProductRef
{
    public long Id { get; init; }
    public string Code { get; init; } = string.Empty;
    public bool Status { get; init; }
    public bool IsPurchasable { get; init; }
    public bool IsStockable { get; init; }
    public int SupplySource { get; init; }
    public bool IsSerialManaged { get; init; }
}

public sealed class WarehouseRef
{
    public long Id { get; init; }
    public string Code { get; init; } = string.Empty;
    public bool Status { get; init; }
}

public sealed class UnitRef
{
    public long Id { get; init; }
}
