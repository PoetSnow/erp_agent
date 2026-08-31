using NXAI.SupplyChain.Domain.Models;

namespace NXAI.SupplyChain.Domain.Ports;

/// <summary>
/// 库存序列号读 Port：查询序列号档案快照及存在性校验。
/// </summary>
public interface IInventorySerialReader
{
    /// <summary>按物料与序列号获取序列号档案快照。</summary>
    Task<InventorySerialSnapshot?> GetMaterialSerialAsync(
        long materialId,
        string serialNo,
        CancellationToken cancellationToken = default);

    /// <summary>按产品与序列号获取序列号档案快照。</summary>
    Task<InventorySerialSnapshot?> GetProductSerialAsync(
        long productId,
        string serialNo,
        CancellationToken cancellationToken = default);

    /// <summary>判断指定物料序列号是否已存在。</summary>
    Task<bool> MaterialSerialExistsAsync(
        long materialId,
        string serialNo,
        CancellationToken cancellationToken = default);

    /// <summary>判断指定产品序列号是否已存在。</summary>
    Task<bool> ProductSerialExistsAsync(
        long productId,
        string serialNo,
        CancellationToken cancellationToken = default);
}
