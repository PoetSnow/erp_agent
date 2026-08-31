using NXAI.SupplyChain.Application.Contracts.Dtos.Inventory;

namespace NXAI.SupplyChain.Application.Contracts.Interfaces;

/// <summary>
/// 库存查询应用服务（结存与序列号）
/// </summary>
public interface IInventoryQueryService : IAppService
{
    /// <summary>
    /// 分页查询库存结存
    /// </summary>
    Task<PageModelDto<InventoryBalanceDto>> GetBalancePagedAsync(InventoryBalanceSearchDto input);

    /// <summary>
    /// 分页查询库存序列号
    /// </summary>
    Task<PageModelDto<InventorySerialDto>> GetSerialPagedAsync(InventorySerialSearchDto input);
}
