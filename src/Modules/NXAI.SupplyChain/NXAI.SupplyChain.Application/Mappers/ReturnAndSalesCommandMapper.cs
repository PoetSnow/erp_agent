using NXAI.SupplyChain.Application.Contracts.Dtos.PurchaseReturn;
using NXAI.SupplyChain.Application.Contracts.Dtos.StockOutbound;
using NXAI.SupplyChain.Domain.Models;

namespace NXAI.SupplyChain.Application.Mappers;

internal static class ReturnAndSalesCommandMapper
{
    public static PurchaseReturnCreationCommand ToCommand(PurchaseReturnCreationDto dto) => new()
    {
        PurchaseOrderId = dto.PurchaseOrderId,
        WarehouseId = dto.WarehouseId,
        ReturnDate = dto.ReturnDate,
        Remark = dto.Remark?.Trim() ?? string.Empty,
        Lines = dto.Lines.Select(x => new PurchaseReturnLineCommand
        {
            PurchaseOrderLineId = x.PurchaseOrderLineId,
            Qty = x.Qty,
            SerialNos = x.SerialNos ?? [],
            Remark = x.Remark?.Trim() ?? string.Empty,
        }).ToList(),
    };

    public static SalesOutboundCreationCommand ToCommand(SalesOutboundCreationDto dto) => new()
    {
        SalesOrderId = dto.SalesOrderId,
        WarehouseId = dto.WarehouseId,
        OutboundDate = dto.OutboundDate,
        Remark = dto.Remark?.Trim() ?? string.Empty,
        Lines = dto.Lines.Select(x => new SalesOutboundLineCommand
        {
            SalesOrderLineId = x.SalesOrderLineId,
            ProductId = x.ProductId,
            Qty = x.Qty,
            UomId = x.UomId,
            ProductSerialNos = x.ProductSerialNos ?? [],
            Remark = x.Remark?.Trim() ?? string.Empty,
        }).ToList(),
    };
}
