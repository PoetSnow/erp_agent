namespace NXAI.Customer.Application;

public sealed class MapperProfile : Profile
{
    public MapperProfile()
    {
        CreateMap(typeof(PagedModel<>), typeof(PageModelDto<>)).ForMember("XData", opt => opt.Ignore());

        this.ConfigureEntityMaps();

        CreateMap<MedicalDictCreationDto, MedicalDict>();
        CreateMap<MedicalDictUpdationDto, MedicalDict>();
        CreateMap<MedicalDict, MedicalDictDto>();

        CreateMap<MedicalDictItemCreationDto, MedicalDictItem>();
        CreateMap<MedicalDictItemUpdationDto, MedicalDictItem>();
        CreateMap<MedicalDictItem, MedicalDictItemDto>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.Id));

        CreateMap<RegulationOutputChannelCreationDto, RegulationOutputChannel>();
        CreateMap<RegulationOutputChannelUpdationDto, RegulationOutputChannel>();
        CreateMap<RegulationOutputChannel, RegulationOutputChannelDto>()
            .ForMember(d => d.ItemType, o => o.MapFrom(s => (RegulationTemplateItemType)s.ItemType));

        CreateMap<RegulationEntitlementSkuCreationDto, RegulationEntitlementSku>()
            .ForMember(d => d.EntitlementSpecJson, o => o.Ignore())
            .ForMember(d => d.StackPolicy, o => o.Ignore())
            .ForMember(d => d.SkuScope, o => o.MapFrom(s => (int)s.SkuScope));
        CreateMap<RegulationEntitlementSkuUpdationDto, RegulationEntitlementSku>()
            .ForMember(d => d.EntitlementSpecJson, o => o.Ignore())
            .ForMember(d => d.StackPolicy, o => o.Ignore())
            .ForMember(d => d.SkuScope, o => o.MapFrom(s => (int)s.SkuScope));

        CreateMap<DiagnosisMatchDimensionCreationDto, DiagnosisMatchDimension>();
        CreateMap<DiagnosisMatchDimensionUpdationDto, DiagnosisMatchDimension>();
        CreateMap<DiagnosisMatchDimension, DiagnosisMatchDimensionDto>();

        CreateMap<DiagnosisMatchDimensionItemCreationDto, DiagnosisMatchDimensionItem>();
        CreateMap<DiagnosisMatchDimensionItemUpdationDto, DiagnosisMatchDimensionItem>();
        CreateMap<DiagnosisMatchDimensionItem, DiagnosisMatchDimensionItemDto>();

        CreateMap<CustomerProfile, CustomerDto>()
            .ForMember(d => d.CustomerType, o => o.MapFrom(s => (CustomerType)s.CustomerType))
            .ForMember(d => d.CustomerKind, o => o.MapFrom(s => (CustomerKind)s.CustomerKind))
            .ForMember(d => d.CustomerStatus, o => o.MapFrom(s => (CustomerStatus)s.CustomerStatus))
            .ForMember(d => d.SourceType, o => o.MapFrom(s => (CustomerSourceType)s.SourceType));
        CreateMap<CustomerProfile, CustomerOptionDto>()
            .ForMember(d => d.CustomerKind, o => o.MapFrom(s => (CustomerKind)s.CustomerKind));
    }
}
