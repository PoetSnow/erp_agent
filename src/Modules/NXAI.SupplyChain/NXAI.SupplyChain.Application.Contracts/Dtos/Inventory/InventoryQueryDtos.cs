namespace NXAI.SupplyChain.Application.Contracts.Dtos.Inventory;

/// <summary>
/// 数量库存账查询
/// </summary>
public class InventoryBalanceSearchDto : SearchPagedDto
{
    /// <summary>仓库 Id 筛选</summary>
    public long? WarehouseId { get; set; }
    /// <summary>物料 Id 筛选</summary>
    public long? MaterialId { get; set; }
    /// <summary>产品 Id 筛选</summary>
    public long? ProductId { get; set; }
}

/// <summary>
/// 数量库存账
/// </summary>
[Serializable]
public class InventoryBalanceDto
{
    /// <summary>主键</summary>
    public long Id { get; set; }
    /// <summary>仓库 Id</summary>
    public long WarehouseId { get; set; }
    /// <summary>物料 Id</summary>
    public long? MaterialId { get; set; }
    /// <summary>产品 Id</summary>
    public long? ProductId { get; set; }
    /// <summary>现存量</summary>
    public decimal QtyOnHand { get; set; }
    /// <summary>预留量</summary>
    public decimal QtyReserved { get; set; }
}

/// <summary>
/// 序列号库存档案查询
/// </summary>
public class InventorySerialSearchDto : SearchPagedDto
{
    /// <summary>仓库 Id 筛选</summary>
    public long? WarehouseId { get; set; }
    /// <summary>物料 Id 筛选</summary>
    public long? MaterialId { get; set; }
    /// <summary>产品 Id 筛选</summary>
    public long? ProductId { get; set; }
    /// <summary>序列号状态筛选</summary>
    public int? Status { get; set; }
}

/// <summary>
/// 序列号库存档案
/// </summary>
[Serializable]
public class InventorySerialDto
{
    /// <summary>主键</summary>
    public long Id { get; set; }
    /// <summary>物料 Id</summary>
    public long? MaterialId { get; set; }
    /// <summary>产品 Id</summary>
    public long? ProductId { get; set; }
    /// <summary>序列号</summary>
    public string SerialNo { get; set; } = string.Empty;
    /// <summary>所在仓库 Id</summary>
    public long WarehouseId { get; set; }
    /// <summary>状态（1=在库，2=已领料，3=已组装，4=已退料，5=已售出，6=已退供应商）</summary>
    public int Status { get; set; }
    /// <summary>关联入库单 Id</summary>
    public long? StockInboundId { get; set; }
    /// <summary>关联生产工单 Id</summary>
    public long? WorkOrderId { get; set; }
    /// <summary>关联产品单元 Id</summary>
    public long? ProductUnitId { get; set; }
    /// <summary>备注</summary>
    public string Remark { get; set; } = string.Empty;
}
