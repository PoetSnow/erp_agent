namespace NXAI.SupplyChain.Domain.Models;

public sealed class InventorySerialSnapshot
{
    public long Id { get; init; }
    public long? MaterialId { get; init; }
    public long? ProductId { get; init; }
    public string SerialNo { get; init; } = string.Empty;
    public int Status { get; init; }
    public long WarehouseId { get; init; }
    public long? WorkOrderId { get; init; }
    public long? ProductUnitId { get; init; }
}

public sealed class InventoryBalanceSnapshot
{
    public long WarehouseId { get; init; }
    public long? MaterialId { get; init; }
    public long? ProductId { get; init; }
    public decimal QtyOnHand { get; init; }
}

public sealed record RegisterMaterialSerialWriteCommand(
    long StockInboundId,
    long WarehouseId,
    long MaterialId,
    string SerialNo);

public sealed record RegisterProductSerialWriteCommand(
    long StockInboundId,
    long WarehouseId,
    long ProductId,
    string SerialNo,
    long? WorkOrderId,
    long? ProductUnitId);

public sealed record UpdateInventorySerialWriteCommand(
    long SerialId,
    int Status,
    long? WarehouseId = null,
    long? WorkOrderId = null,
    long? ProductUnitId = null,
    bool ClearWorkOrderId = false,
    bool ClearProductUnitId = false);
