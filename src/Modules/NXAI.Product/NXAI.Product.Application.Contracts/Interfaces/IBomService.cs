using NXAI.Product.Application.Contracts.Dtos;

namespace NXAI.Product.Application.Contracts.Interfaces;

/// <summary>
/// BOM 头应用服务。
/// </summary>
public interface IBomService : IAppService
{
    /// <summary>创建。</summary>
    Task<ServiceResult<IdDto>> CreateAsync(BomCreationDto input);
    /// <summary>Create Manufacturing。</summary>
    Task<ServiceResult<IdDto>> CreateManufacturingAsync(BomCreationDto input);
    /// <summary>Create Sales Kit。</summary>
    Task<ServiceResult<IdDto>> CreateSalesKitAsync(BomCreationDto input);
    /// <summary>更新。</summary>
    Task<ServiceResult> UpdateAsync(long id, BomUpdationDto input);
    /// <summary>删除。</summary>
    Task<ServiceResult> DeleteAsync(long[] ids);
    /// <summary>按主键获取。</summary>
    Task<BomDto?> GetAsync(long id);
    /// <summary>分页查询。</summary>
    Task<PageModelDto<BomDto>> GetPagedAsync(SearchPagedDto input);
    /// <summary>Get Manufacturing Paged。</summary>
    Task<PageModelDto<BomDto>> GetManufacturingPagedAsync(SearchPagedDto input);
    /// <summary>Get Sales Kit Paged。</summary>
    Task<PageModelDto<BomDto>> GetSalesKitPagedAsync(SearchPagedDto input);
}
