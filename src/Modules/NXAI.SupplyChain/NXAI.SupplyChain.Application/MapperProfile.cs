using AutoMapper;
using NXAI.SupplyChain.Application.Contracts.Dtos.PurchaseOrder;
using NXAI.SupplyChain.Application.Contracts.Dtos.StockInbound;
using NXAI.SupplyChain.Domain.Aggregates;

namespace NXAI.SupplyChain.Application;

public sealed class MapperProfile : Profile
{
    public MapperProfile()
    {
        CreateMap(typeof(PagedModel<>), typeof(PageModelDto<>)).ForMember("XData", opt => opt.Ignore());
        CreateMap<PurchaseOrder, PurchaseOrderDto>();
        CreateMap<PurchaseOrderLine, PurchaseOrderLineDto>();
        CreateMap<StockInbound, StockInboundDto>();
        CreateMap<StockInboundLine, StockInboundLineDto>();
    }
}
