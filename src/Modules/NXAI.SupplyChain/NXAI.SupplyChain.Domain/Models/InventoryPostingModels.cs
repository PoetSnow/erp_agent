using NXAI.SupplyChain.Domain.Aggregates;

namespace NXAI.SupplyChain.Domain.Models;

public sealed class InventoryLedgerLineCommand
{
    public long WarehouseId { get; init; }
    public long? MaterialId { get; init; }
    public long? ProductId { get; init; }
    public decimal Qty { get; init; }
    public int TransactionType { get; init; }
    public int BizType { get; init; }
    public long BizDocId { get; init; }
    public long BizDocLineId { get; init; }
    public string TransactionNo { get; init; } = string.Empty;
    public string Remark { get; init; } = string.Empty;
    /// <summary>库存校验失败提示用（如成品编码/名称）。</summary>
    public string ItemLabel { get; init; } = string.Empty;
}

public sealed class RegisterMaterialSerialFromInboundCommand
{
    public long StockInboundId { get; init; }
    public long WarehouseId { get; init; }
    public long MaterialId { get; init; }
    public IReadOnlyList<string> SerialNos { get; init; } = [];
}

public sealed class RegisterProductSerialFromInboundCommand
{
    public long StockInboundId { get; init; }
    public long WarehouseId { get; init; }
    public long ProductId { get; init; }
    public long? WorkOrderId { get; init; }
    public long? ProductUnitId { get; init; }
    public IReadOnlyList<string> SerialNos { get; init; } = [];
}

public sealed class StockInboundPostPlan
{
    public DateTime PostedTime { get; init; }
    public IReadOnlyList<InventoryLedgerLineCommand> LedgerLines { get; init; } = [];
    public IReadOnlyList<RegisterMaterialSerialFromInboundCommand> MaterialSerials { get; init; } = [];
    public IReadOnlyList<RegisterProductSerialFromInboundCommand> ProductSerials { get; init; } = [];
}

public sealed class MarkProductSoldCommand
{
    public long ProductId { get; init; }
    public IReadOnlyList<string> SerialNos { get; init; } = [];
}

public sealed class StockOutboundPostPlan
{
    public DateTime PostedTime { get; init; }
    public IReadOnlyList<InventoryLedgerLineCommand> LedgerLines { get; init; } = [];
    public IReadOnlyList<MarkProductSoldCommand> SoldSerials { get; init; } = [];
}

public sealed class RemoveMaterialSerialForReturnCommand
{
    public long MaterialId { get; init; }
    public IReadOnlyList<string> SerialNos { get; init; } = [];
}

public sealed class PurchaseReturnPostPlan
{
    public DateTime PostedTime { get; init; }
    public IReadOnlyList<InventoryLedgerLineCommand> LedgerLines { get; init; } = [];
    public IReadOnlyList<RemoveMaterialSerialForReturnCommand> RemovedSerials { get; init; } = [];
}

public sealed class ReturnMaterialSerialToWarehouseCommand
{
    public long WorkOrderId { get; init; }
    public long WarehouseId { get; init; }
    public long MaterialId { get; init; }
    public IReadOnlyList<string> SerialNos { get; init; } = [];
}

public sealed class MaterialReturnPostPlan
{
    public DateTime PostedTime { get; init; }
    public IReadOnlyList<InventoryLedgerLineCommand> LedgerLines { get; init; } = [];
    public IReadOnlyList<ReturnMaterialSerialToWarehouseCommand> ReturnedSerials { get; init; } = [];
}

public sealed class StockInboundDraftResult
{
    public required StockInbound Inbound { get; init; }
    public IReadOnlyList<Entities.StockInboundSerial> DraftSerials { get; init; } = [];
}
