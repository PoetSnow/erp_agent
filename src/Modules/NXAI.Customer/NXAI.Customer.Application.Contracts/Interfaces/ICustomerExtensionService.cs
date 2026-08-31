using NXAI.Customer.Application.Contracts.Dtos;

namespace NXAI.Customer.Application.Contracts.Interfaces;

/// <summary>
/// 客户扩展能力：私有化、API、计费。
/// </summary>
public interface ICustomerExtensionService : IAppService
{
    Task<CustomerPrivateDeployDto?> GetPrivateDeployAsync(long customerId, CancellationToken cancellationToken = default);
    Task<ServiceResult> SavePrivateDeployAsync(long customerId, CustomerPrivateDeploySaveDto input, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CustomerApiKeyDto>> ListApiKeysAsync(long customerId, CancellationToken cancellationToken = default);
    Task<ServiceResult<CustomerApiKeyCreatedDto>> CreateApiKeyAsync(long customerId, CustomerApiKeyCreationDto input, CancellationToken cancellationToken = default);
    Task<ServiceResult> DisableApiKeyAsync(long customerId, long keyId, CancellationToken cancellationToken = default);

    Task<PageModelDto<CustomerApiCallLogDto>> GetApiCallLogsPagedAsync(CustomerApiCallLogSearchDto input, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CustomerBillingModeDto>> ListBillingModesAsync(CancellationToken cancellationToken = default);
    Task<CustomerBillingAccountDto?> GetBillingAccountAsync(long customerId, CancellationToken cancellationToken = default);
    Task<ServiceResult> SaveBillingAccountAsync(long customerId, CustomerBillingAccountSaveDto input, CancellationToken cancellationToken = default);
    Task<ServiceResult> TopUpBalanceAsync(long customerId, CustomerBalanceTopUpDto input, CancellationToken cancellationToken = default);
    Task<PageModelDto<CustomerBalanceTransactionDto>> GetBalanceTransactionsPagedAsync(CustomerBalanceTransactionSearchDto input, CancellationToken cancellationToken = default);
}
