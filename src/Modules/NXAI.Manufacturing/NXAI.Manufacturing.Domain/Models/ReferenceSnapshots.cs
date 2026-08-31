namespace NXAI.Manufacturing.Domain.Models;

/// <summary>
/// 外域产品快照（由 Application 经 Reader 加载后传入 Domain）。
/// </summary>
public sealed class ProductRef
{
    public long Id { get; init; }
    public string Code { get; init; } = string.Empty;
    public bool Status { get; init; }
    public bool IsProducible { get; init; }
    public bool IsStockable { get; init; }
    public int SupplySource { get; init; }
    public long BaseUomId { get; init; }
}

public sealed class BomHeaderRef
{
    public long Id { get; init; }
    public int BomType { get; init; }
    public long OutputProductId { get; init; }
}

public sealed class BomMaterialLineRef
{
    public long Id { get; init; }
    public long BomId { get; init; }
    public int LineType { get; init; }
    public long? MaterialId { get; init; }
    public bool IsOptional { get; init; }
    public string MaterialCode { get; init; } = string.Empty;
    public string MaterialName { get; init; } = string.Empty;
    public decimal Qty { get; init; }
    public decimal LossRate { get; init; }
    public long UomId { get; init; }
    public int SortNo { get; init; }
}

public sealed class WarehouseRef
{
    public long Id { get; init; }
    public string Code { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public bool Status { get; init; }

    public string DisplayName =>
        string.IsNullOrWhiteSpace(Code) ? Name : $"{Code} - {Name}";
}

/// <summary>
/// 外域物料快照。
/// </summary>
public sealed class MaterialRef
{
    public long MaterialId { get; init; }
    public string Code { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public bool IsSerialManaged { get; init; }

    public string DisplayName =>
        string.IsNullOrWhiteSpace(Code) ? Name : $"{Code} - {Name}";
}
