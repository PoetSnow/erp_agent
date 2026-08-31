using NXAI.SupplyChain.Application.Contracts.Dtos.Inventory;
using NXAI.SupplyChain.Application.Contracts.Interfaces;
using NXAI.SupplyChain.Domain.Queries;

namespace NXAI.SupplyChain.Infrastructure.Queries;

internal sealed class InventoryQueryAppService(IInventoryQuery inventoryQuery)
    : AbstractAppService, IInventoryQueryService
{
    /// <inheritdoc />
    public async Task<PageModelDto<InventoryBalanceDto>> GetBalancePagedAsync(InventoryBalanceSearchDto input)
    {
        input.TrimStringFields();
        var result = await inventoryQuery.SearchBalancesAsync(new InventoryBalanceSearchCriteria
        {
            WarehouseId = input.WarehouseId,
            MaterialId = input.MaterialId,
            ProductId = input.ProductId,
            Skip = input.SkipRows(),
            Take = input.PageSize,
        });

        if (result.Total == 0)
        {
            return new PageModelDto<InventoryBalanceDto>(input);
        }

        return new PageModelDto<InventoryBalanceDto>(
            input,
            result.Items.Select(x => new InventoryBalanceDto
            {
                Id = x.Id,
                WarehouseId = x.WarehouseId,
                MaterialId = x.MaterialId,
                ProductId = x.ProductId,
                QtyOnHand = x.QtyOnHand,
                QtyReserved = x.QtyReserved,
            }).ToList(),
            result.Total);
    }

    /// <inheritdoc />
    public async Task<PageModelDto<InventorySerialDto>> GetSerialPagedAsync(InventorySerialSearchDto input)
    {
        input.TrimStringFields();
        var result = await inventoryQuery.SearchSerialsAsync(new InventorySerialSearchCriteria
        {
            WarehouseId = input.WarehouseId,
            MaterialId = input.MaterialId,
            ProductId = input.ProductId,
            Status = input.Status,
            Keywords = input.Keywords,
            Skip = input.SkipRows(),
            Take = input.PageSize,
        });

        if (result.Total == 0)
        {
            return new PageModelDto<InventorySerialDto>(input);
        }

        return new PageModelDto<InventorySerialDto>(
            input,
            result.Items.Select(x => new InventorySerialDto
            {
                Id = x.Id,
                MaterialId = x.MaterialId,
                ProductId = x.ProductId,
                SerialNo = x.SerialNo,
                WarehouseId = x.WarehouseId,
                Status = x.Status,
                StockInboundId = x.StockInboundId,
                WorkOrderId = x.WorkOrderId,
                ProductUnitId = x.ProductUnitId,
                Remark = x.Remark,
            }).ToList(),
            result.Total);
    }
}
