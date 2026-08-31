using NXAI.Infra.Repository.Interceptor;

using NXAI.Sales.Application.Contracts.Dtos;



namespace NXAI.Sales.Application.Contracts.Interfaces;



public interface ISalesOrderService : IAppService

{

    [OperateLog(LogName = "创建销售订单")]

    [UnitOfWork]

    /// <summary>创建。</summary>
    Task<ServiceResult<IdDto>> CreateAsync(SalesOrderCreationDto input);



    [OperateLog(LogName = "更新销售订单")]

    [UnitOfWork]

    /// <summary>更新。</summary>
    Task<ServiceResult> UpdateAsync(long salesOrderId, SalesOrderUpdationDto input);



    [OperateLog(LogName = "确认销售订单")]

    [UnitOfWork]

    /// <summary>Confirm。</summary>
    Task<ServiceResult> ConfirmAsync(long salesOrderId);



    /// <summary>分页查询。</summary>
    Task<PageModelDto<SalesOrderDto>> GetPagedAsync(SalesOrderSearchDto input);

    /// <summary>按主键获取。</summary>
    Task<SalesOrderDto?> GetAsync(long salesOrderId);

}

