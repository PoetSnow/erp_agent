using NXAI.Customer.Application.Contracts.Dtos;
using NXAI.Shared.Application.Contracts.Interfaces;

namespace NXAI.Customer.Application.Contracts.Interfaces;

/// <summary>
/// Legacy 历史客户档案服务
/// </summary>
public interface ICustomerService : IAppService
{
    Task<ServiceResult<IdDto>> CreateAsync(CustomerCreationDto input);
    Task<ServiceResult> UpdateAsync(long id, CustomerUpdationDto input);
    Task<ServiceResult> DeleteAsync(long[] ids);
    Task<CustomerDto?> GetAsync(long id);
    Task<PageModelDto<CustomerDto>> GetPagedAsync(SearchPagedDto input);
    Task<IReadOnlyList<CustomerOptionDto>> GetOptionsAsync(string? keywords = null);
}
