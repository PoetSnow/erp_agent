using NXAI.Product.Application.Contracts.Dtos;

namespace NXAI.Product.Application.Contracts.Interfaces;

/// <summary>
/// BOM 明细应用服务。
/// </summary>
public interface IBomLineService : IAppService
{
    /// <summary>创建。</summary>
    Task<ServiceResult<IdDto>> CreateAsync(BomLineCreationDto input);
    /// <summary>更新。</summary>
    Task<ServiceResult> UpdateAsync(long id, BomLineUpdationDto input);
    /// <summary>删除。</summary>
    Task<ServiceResult> DeleteAsync(long[] ids);
    /// <summary>按主键获取。</summary>
    Task<BomLineDto?> GetAsync(long id);
    /// <summary>分页查询。</summary>
    Task<PageModelDto<BomLineDto>> GetPagedAsync(SearchPagedDto input);
}
