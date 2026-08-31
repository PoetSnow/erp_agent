using NXAI.SupplyChain.Domain.Models;

namespace NXAI.SupplyChain.Domain.Ports;

/// <summary>
/// 序列号档案写入 Port：仅执行 INSERT/UPDATE，不含校验与查询。
/// </summary>
public interface IInventorySerialPort
{
    /// <summary>批量登记物料序列号档案。</summary>
    Task RegisterMaterialSerialsAsync(
        IReadOnlyList<RegisterMaterialSerialWriteCommand> commands,
        CancellationToken cancellationToken = default);

    /// <summary>批量登记产品序列号档案。</summary>
    Task RegisterProductSerialsAsync(
        IReadOnlyList<RegisterProductSerialWriteCommand> commands,
        CancellationToken cancellationToken = default);

    /// <summary>批量更新序列号档案状态等信息。</summary>
    Task UpdateSerialsAsync(
        IReadOnlyList<UpdateInventorySerialWriteCommand> commands,
        CancellationToken cancellationToken = default);
}
