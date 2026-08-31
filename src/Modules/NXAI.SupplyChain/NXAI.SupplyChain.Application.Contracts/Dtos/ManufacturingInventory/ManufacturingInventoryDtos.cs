namespace NXAI.SupplyChain.Application.Contracts.Dtos.ManufacturingInventory;

public class MaterialIssueLineDto
{
    public long MaterialId { get; set; }
    public decimal Qty { get; set; }
    public long? BizDocLineId { get; set; }
    public List<string> SerialNos { get; set; } = [];
    public string MaterialDisplayName { get; set; } = string.Empty;
}

public class MaterialIssueDto
{
    public long WarehouseId { get; set; }
    public long BizDocId { get; set; }
    public string TransactionNoPrefix { get; set; } = string.Empty;
    public string WarehouseDisplayName { get; set; } = string.Empty;
    public List<MaterialIssueLineDto> Lines { get; set; } = [];
}

public class ProductionInboundCreationDto
{
    public long WorkOrderId { get; set; }
    public long WarehouseId { get; set; }
    public long ProductId { get; set; }
    public decimal Qty { get; set; }
    public long UomId { get; set; }
    public DateTime? InboundDate { get; set; }
    public string Remark { get; set; } = string.Empty;
    public List<string> ProductSerialNos { get; set; } = [];
}

public class InventorySerialRefDto
{
    public long Id { get; set; }
    public long? WorkOrderId { get; set; }
}

public class MaterialReturnLedgerLineDto
{
    public long WarehouseId { get; set; }
    public long MaterialId { get; set; }
    public decimal Qty { get; set; }
    public int TransactionType { get; set; }
    public int BizType { get; set; }
    public long BizDocId { get; set; }
    public long BizDocLineId { get; set; }
    public string TransactionNo { get; set; } = string.Empty;
}

public class MaterialReturnSerialBatchDto
{
    public long WorkOrderId { get; set; }
    public long WarehouseId { get; set; }
    public long MaterialId { get; set; }
    public List<string> SerialNos { get; set; } = [];
}

public class MaterialReturnPostDto
{
    public List<MaterialReturnLedgerLineDto> LedgerLines { get; set; } = [];
    public List<MaterialReturnSerialBatchDto> ReturnedSerials { get; set; } = [];
}
