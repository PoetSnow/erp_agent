using NXAI.SupplyChain.Domain.Models;

namespace NXAI.SupplyChain.Domain.Ports;

/// <summary>
/// 库存台账写入 Port：仅执行余额变更与流水落库，不含校验。
/// </summary>
public interface IInventoryLedgerPort
{
    /// <summary>应用单行库存台账变更（余额与流水）。</summary>
    Task ApplyLineAsync(InventoryLedgerLineCommand line, CancellationToken cancellationToken = default);
}
