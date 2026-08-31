using AutoMapper;
using NXAI.Product.Application.Contracts.Dtos;

namespace NXAI.Product.Application;

public sealed class MapperProfile : Profile
{
    public MapperProfile()
    {
        CreateMap(typeof(PagedModel<>), typeof(PageModelDto<>)).ForMember("XData", opt => opt.Ignore());

        CreateMap<ProductCreationDto, ProductEntity>();
        CreateMap<ProductUpdationDto, ProductEntity>();
        CreateMap<ProductEntity, ProductDto>();

        CreateMap<BomCreationDto, Bom>();
        CreateMap<BomUpdationDto, Bom>();
        CreateMap<Bom, BomDto>();

        CreateMap<BomLineCreationDto, BomLine>();
        CreateMap<BomLineUpdationDto, BomLine>();
        CreateMap<BomLine, BomLineDto>();
    }
}
