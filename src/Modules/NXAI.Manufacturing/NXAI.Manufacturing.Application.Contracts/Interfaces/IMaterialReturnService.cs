using NXAI.Infra.Repository;
using NXAI.Infra.Repository.Interceptor;
using NXAI.Manufacturing.Application.Contracts.Dtos;

namespace NXAI.Manufacturing.Application.Contracts.Interfaces;

/// <summary>
/// 生产退料单应用服务契约（单据在生产域，过账库存副作用在供应链域）。
/// </summary>
public interface IMaterialReturnService : IAppService
{
    /// <summary>创建草稿退料单（含明细与序列号子表）。</summary>
    /// <param name="input">创建参数。</param>
    /// <returns>新退料单 Id。</returns>
    Task<ServiceResult<IdDto>> CreateAsync(MaterialReturnCreationDto input);

    /// <summary>
    /// 退料过账：增加库存、SN 回库，并将单据置为已过账。
    /// <para>使用 <see cref="ModuleUnitOfWorkScope.ManufacturingWithSupplyChain"/> 与库存账同事务提交。</para>
    /// </summary>
    /// <param name="materialReturnId">退料单主键。</param>
    [UnitOfWork(ModuleScope = ModuleUnitOfWorkScope.ManufacturingWithSupplyChain)]
    Task<ServiceResult> PostAsync(long materialReturnId);

    /// <summary>分页查询退料单。</summary>
    /// <param name="input">分页与筛选条件。</param>
    Task<PageModelDto<MaterialReturnDto>> GetPagedAsync(MaterialReturnSearchDto input);

    /// <summary>按 Id 获取退料单详情（含明细行）。</summary>
    /// <param name="materialReturnId">退料单主键。</param>
    Task<MaterialReturnDto?> GetAsync(long materialReturnId);
}
