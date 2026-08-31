using NXAI.Shared.Application.Contracts.Interfaces;

namespace NXAI.Customer.Application.Contracts.Interfaces;

/// <summary>
/// 跨模块读取 Legacy 客户是否存在（只读）。
/// </summary>
public interface ICustomerReader : IAppService
{
    Task<bool> ExistsAsync(long customerId, CancellationToken cancellationToken = default);
}
