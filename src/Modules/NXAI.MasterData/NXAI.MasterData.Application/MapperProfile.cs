using AutoMapper;
using NXAI.MasterData.Application.Contracts.Dtos;

namespace NXAI.MasterData.Application;

public sealed class MapperProfile : Profile
{
    public MapperProfile()
    {
        CreateMap(typeof(PagedModel<>), typeof(PageModelDto<>)).ForMember("XData", opt => opt.Ignore());

        this.ConfigureMasterDataEntityMaps();

        CreateMap<SupplierCreationDto, Supplier>();
        CreateMap<SupplierUpdationDto, Supplier>();
        CreateMap<Supplier, SupplierDto>();

        CreateMap<UnitCreationDto, Unit>();
        CreateMap<UnitUpdationDto, Unit>();
        CreateMap<Unit, UnitDto>();

        CreateMap<WarehouseCreationDto, Warehouse>();
        CreateMap<WarehouseUpdationDto, Warehouse>();
        CreateMap<Warehouse, WarehouseDto>();

        CreateMap<ServiceRegionCreationDto, ServiceRegion>();
        CreateMap<ServiceRegionUpdationDto, ServiceRegion>();
        CreateMap<ServiceRegion, ServiceRegionDto>();

        CreateMap<AlgorithmProviderCreationDto, AlgorithmProvider>()
            .ForMember(d => d.Modality, o => o.Ignore());
        CreateMap<AlgorithmProviderUpdationDto, AlgorithmProvider>()
            .ForMember(d => d.Modality, o => o.Ignore());
        CreateMap<AlgorithmProvider, AlgorithmProviderDto>()
            .ForMember(d => d.Modality, o => o.MapFrom(s => (AlgorithmModality)s.Modality));

        CreateMap<AlgorithmConfigCreationDto, AlgorithmConfig>()
            .ForMember(d => d.Modality, o => o.Ignore())
            .ForMember(d => d.ProviderCode, o => o.Ignore())
            .ForMember(d => d.ProviderName, o => o.Ignore())
            .ForMember(d => d.Endpoint, o => o.Ignore())
            .ForMember(d => d.ConfigJson, o => o.Ignore());
        CreateMap<AlgorithmConfigUpdationDto, AlgorithmConfig>()
            .ForMember(d => d.Modality, o => o.Ignore())
            .ForMember(d => d.ProviderCode, o => o.Ignore())
            .ForMember(d => d.ProviderName, o => o.Ignore())
            .ForMember(d => d.Endpoint, o => o.Ignore())
            .ForMember(d => d.ConfigJson, o => o.Ignore());
        CreateMap<AlgorithmConfig, AlgorithmConfigDto>()
            .ForMember(d => d.Modality, o => o.MapFrom(s => (AlgorithmModality)s.Modality));

        CreateMap<AsrConfigCreationDto, AsrConfig>();
        CreateMap<AsrConfigUpdationDto, AsrConfig>();
        CreateMap<AsrConfig, AsrConfigDto>();
    }
}
