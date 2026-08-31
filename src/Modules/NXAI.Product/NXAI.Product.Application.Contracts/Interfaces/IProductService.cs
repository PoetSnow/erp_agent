using NXAI.Product.Application.Contracts.Dtos;

namespace NXAI.Product.Application.Contracts.Interfaces;

/// <summary>
/// 产品主档应用服务。
/// </summary>
public interface IProductService : IAppService
{
    /// <summary>创建。</summary>
    Task<ServiceResult<IdDto>> CreateAsync(ProductCreationDto input);
    /// <summary>更新。</summary>
    Task<ServiceResult> UpdateAsync(long id, ProductUpdationDto input);
    /// <summary>删除。</summary>
    Task<ServiceResult> DeleteAsync(long[] ids);
    /// <summary>按主键获取。</summary>
    Task<ProductDto?> GetAsync(long id);
    /// <summary>分页查询。</summary>
    Task<PageModelDto<ProductDto>> GetPagedAsync(SearchPagedDto input);
}
