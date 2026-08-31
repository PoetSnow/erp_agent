using NXAI.Infra.Repository;
using NXAI.Infra.Repository.Interceptor;
using NXAI.Manufacturing.Application.Contracts.Dtos;

namespace NXAI.Manufacturing.Application.Contracts.Interfaces;

/// <summary>
/// 生产工单与领料单应用服务契约。
/// </summary>
public interface IWorkOrderService : IAppService
{
    /// <summary>创建草稿生产工单。</summary>
    Task<ServiceResult<IdDto>> CreateAsync(WorkOrderCreationDto input);

    /// <summary>更新草稿工单。</summary>
    Task<ServiceResult> UpdateAsync(long id, WorkOrderUpdationDto input);

    /// <summary>批量软删除草稿工单。</summary>
    Task<ServiceResult> DeleteAsync(long[] ids);

    /// <summary>获取工单详情。</summary>
    Task<WorkOrderDto?> GetAsync(long id);

    /// <summary>分页查询工单。</summary>
    Task<PageModelDto<WorkOrderDto>> GetPagedAsync(SearchPagedDto input);

    /// <summary>下达工单。</summary>
    Task<ServiceResult> ReleaseAsync(long id);

    /// <summary>作废生产工单（草稿，或已下达且未领料/未完工/无 Unit）。</summary>
    Task<ServiceResult> CancelAsync(long id);

    /// <summary>分页查询领料单。</summary>
    Task<PageModelDto<WorkOrderIssueDto>> GetIssuesPagedAsync(WorkOrderIssueSearchDto input);

    /// <summary>为工单创建草稿领料单。</summary>
    Task<ServiceResult<IdDto>> CreateIssueAsync(WorkOrderIssueCreationDto input);

    /// <summary>更新草稿领料单明细（仅校验数量/SN 格式与工单可领余量，不校验仓库库存）。</summary>
    Task<ServiceResult> UpdateIssueAsync(long issueId, WorkOrderIssueUpdationDto input);

    /// <summary>作废草稿领料单。</summary>
    Task<ServiceResult> CancelIssueAsync(long issueId);

    /// <summary>
    /// 领料过账：扣库存、登记 SN、更新领料单与工单状态。
    /// <para>使用 <see cref="ModuleUnitOfWorkScope.ManufacturingWithSupplyChain"/> 保证 Mfg 与 SC 原子提交。</para>
    /// </summary>
    /// <param name="issueId">领料单 Id。</param>
    /// <param name="input">过账明细（实领数量与 SN）；null 表示按草稿全量过账。</param>
    [UnitOfWork(ModuleScope = ModuleUnitOfWorkScope.ManufacturingWithSupplyChain)]
    Task<ServiceResult> PostIssueAsync(long issueId, WorkOrderIssuePostDto? input = null);

    /// <summary>获取领料单详情（含明细与 SN）。</summary>
    Task<WorkOrderIssueDto?> GetIssueAsync(long issueId);

    /// <summary>按主键读取历史完工入库单（legacy，只读；新流程请使用 ProductUnit 成品入库）。</summary>
    Task<WorkOrderReceiptDto?> GetReceiptAsync(long receiptId);
}
