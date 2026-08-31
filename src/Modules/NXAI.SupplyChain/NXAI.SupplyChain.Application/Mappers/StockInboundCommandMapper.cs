using NXAI.SupplyChain.Application.Contracts.Dtos.StockInbound;
using NXAI.SupplyChain.Domain.Models;

namespace NXAI.SupplyChain.Application.Mappers;

internal static class StockInboundCommandMapper
{
    public static PurchaseInboundCreationCommand ToCreationCommand(PurchaseInboundCreationDto dto) =>
        new()
        {
            PurchaseOrderId = dto.PurchaseOrderId,
            WarehouseId = dto.WarehouseId,
            InboundDate = dto.InboundDate,
            Remark = dto.Remark?.Trim() ?? string.Empty,
            Lines = dto.Lines.Select(x => new PurchaseInboundLineCommand
            {
                PurchaseOrderLineId = x.PurchaseOrderLineId,
                Qty = x.Qty,
                SerialNos = x.SerialNos?.Select(s => s.Trim()).Where(s => !string.IsNullOrWhiteSpace(s)).ToList() ?? [],
                Remark = x.Remark?.Trim() ?? string.Empty,
            }).ToList(),
        };
}
