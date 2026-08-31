using NXAI.Infra.Repository;

namespace NXAI.SupplyChain.Domain.Entities;

/// <summary>
/// 数量库存账
/// </summary>
public class InventoryBalance : EfFullAuditEntity
{
    /// <summary>仓库 Id。</summary>
    public long WarehouseId { get; set; }
    /// <summary>物料 Id。</summary>
    public long? MaterialId { get; set; }
    /// <summary>产品 Id。</summary>
    public long? ProductId { get; set; }
    /// <summary>账面数量。</summary>
    public decimal QtyOnHand { get; set; }
    /// <summary>预留数量。</summary>
    public decimal QtyReserved { get; set; }
    /// <summary>乐观锁版本号。</summary>
    public int Version { get; set; }
}
