using NXAI.Sales.Application.Contracts.Dtos;
using NXAI.Sales.Domain.Models;

namespace NXAI.Sales.Application.Mappers;

internal static class SalesOrderCommandMapper
{
    public static SalesOrderCreationCommand ToCommand(SalesOrderCreationDto dto) => new()
    {
        IdempotencyKey = dto.IdempotencyKey?.Trim() ?? string.Empty,
        ServiceRegionId = dto.ServiceRegionId,
        CustomerId = dto.CustomerId,
        OrderDate = dto.OrderDate,
        ChannelType = dto.ChannelType,
        ChannelSource = dto.ChannelSource?.Trim() ?? string.Empty,
        ExternalOrderNo = dto.ExternalOrderNo?.Trim() ?? string.Empty,
        DeliveryMode = dto.DeliveryMode,
        ConsigneeName = dto.ConsigneeName?.Trim() ?? string.Empty,
        ConsigneeMobile = dto.ConsigneeMobile?.Trim() ?? string.Empty,
        ConsigneeRegionCode = dto.ConsigneeRegionCode?.Trim() ?? string.Empty,
        ConsigneeAddress = dto.ConsigneeAddress?.Trim() ?? string.Empty,
        Currency = dto.Currency?.Trim() ?? "CNY",
        Remark = dto.Remark?.Trim() ?? string.Empty,
        Kits = dto.Kits.Select(ToKitCommand).ToList(),
        LinePrices = dto.LinePrices.Select(ToLinePriceCommand).ToList(),
    };

    public static SalesOrderUpdateCommand ToUpdateCommand(SalesOrderUpdationDto dto) => new()
    {
        ServiceRegionId = dto.ServiceRegionId,
        CustomerId = dto.CustomerId,
        ChannelType = dto.ChannelType,
        ChannelSource = dto.ChannelSource?.Trim() ?? string.Empty,
        ExternalOrderNo = dto.ExternalOrderNo?.Trim() ?? string.Empty,
        DeliveryMode = dto.DeliveryMode,
        ConsigneeName = dto.ConsigneeName?.Trim() ?? string.Empty,
        ConsigneeMobile = dto.ConsigneeMobile?.Trim() ?? string.Empty,
        ConsigneeRegionCode = dto.ConsigneeRegionCode?.Trim() ?? string.Empty,
        ConsigneeAddress = dto.ConsigneeAddress?.Trim() ?? string.Empty,
        Currency = dto.Currency?.Trim() ?? "CNY",
        Remark = dto.Remark?.Trim() ?? string.Empty,
        Kits = dto.Kits.Select(ToKitCommand).ToList(),
        LinePrices = dto.LinePrices.Select(ToLinePriceCommand).ToList(),
    };

    private static SalesOrderKitCommand ToKitCommand(SalesOrderKitDto dto) => new()
    {
        SalesKitBomId = dto.SalesKitBomId,
        KitQty = dto.KitQty,
    };

    private static SalesOrderLinePriceCommand ToLinePriceCommand(SalesOrderLinePriceDto dto) => new()
    {
        Id = dto.Id,
        SalesOrderKitId = dto.SalesOrderKitId,
        SalesKitBomId = dto.SalesKitBomId,
        BomLineId = dto.BomLineId,
        UnitPrice = dto.UnitPrice,
    };
}
