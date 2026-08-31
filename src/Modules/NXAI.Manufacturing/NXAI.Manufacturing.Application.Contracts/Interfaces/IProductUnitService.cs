using NXAI.Infra.Repository;
using NXAI.Infra.Repository.Interceptor;
using NXAI.Manufacturing.Application.Contracts.Dtos;

namespace NXAI.Manufacturing.Application.Contracts.Interfaces;

/// <summary>
/// 生产 Unit（单台追溯）应用服务契约。
/// </summary>
public interface IProductUnitService : IAppService
{
    /// <summary>在指定工单下创建 Unit。</summary>
    Task<ServiceResult<IdDto>> CreateAsync(ProductUnitCreationDto input);

    /// <summary>
    /// 绑定单个 BOM 关键件 SN（测试通过后）。
    /// <para>跨模块事务：更新 Unit 组件 + SC 标记 SN 已装配。</para>
    /// </summary>
    [UnitOfWork(ModuleScope = ModuleUnitOfWorkScope.ManufacturingWithSupplyChain)]
    Task<ServiceResult> BindComponentAsync(long productUnitId, ProductUnitBindComponentDto input);

    /// <summary>
    /// 批量绑定 BOM 要求的全部关键件 SN。
    /// <para>跨模块事务：更新 Unit 组件 + SC 标记 SN 已装配。</para>
    /// </summary>
    [UnitOfWork(ModuleScope = ModuleUnitOfWorkScope.ManufacturingWithSupplyChain)]
    Task<ServiceResult> BindComponentsAsync(long productUnitId, ProductUnitBindComponentsDto input);

    /// <summary>记录 Unit 功能测试轮次与结果。</summary>
    Task<ServiceResult> RecordTestAsync(long productUnitId, ProductUnitTestDto input);

    /// <summary>封盖并生成产品 SN。</summary>
    Task<ServiceResult<ProductUnitDto>> SealAsync(long productUnitId);

    /// <summary>
    /// 批量成品入库：SC 生产入库 + 更新 Unit/工单 + 注册设备档案。
    /// <para>跨模块事务：Mfg + SC + Devices。</para>
    /// </summary>
    [UnitOfWork(ModuleScope = ModuleUnitOfWorkScope.ManufacturingWithSupplyChainAndDevices)]
    Task<ServiceResult<IdDto>> CreateProductionInboundAsync(ProductUnitInboundDto input);

    /// <summary>获取 Unit 详情。</summary>
    Task<ProductUnitDto?> GetAsync(long productUnitId);

    /// <summary>分页查询 Unit。</summary>
    Task<PageModelDto<ProductUnitDto>> GetPagedAsync(SearchPagedDto input);
}
