using AutoMapper;
using NXAI.MasterData.Application.Contracts.Dtos;
using NXAI.MasterData.Application.Contracts.Enums;
using NXAI.MasterData.Repository.Entities;

namespace NXAI.MasterData.Application;

internal static class MasterDataEntityMapExtensions
{
    public static void ConfigureMasterDataEntityMaps(this Profile profile)
    {
        profile.CreateMap<MaterialCreationDto, Material>()
            .ForMember(d => d.MaterialType, o => o.MapFrom(s => (int)s.MaterialType));
        profile.CreateMap<MaterialUpdationDto, Material>()
            .ForMember(d => d.MaterialType, o => o.MapFrom(s => (int)s.MaterialType));
        profile.CreateMap<Material, MaterialDto>()
            .ForMember(d => d.MaterialType, o => o.MapFrom(s => (MaterialType)s.MaterialType));

        profile.CreateMap<MaterialCategoryCreationDto, MaterialCategory>()
            .ForMember(d => d.MaterialType, o => o.MapFrom(s => s.MaterialType.HasValue ? (int?)s.MaterialType : null));
        profile.CreateMap<MaterialCategoryUpdationDto, MaterialCategory>()
            .ForMember(d => d.MaterialType, o => o.MapFrom(s => s.MaterialType.HasValue ? (int?)s.MaterialType : null));
        profile.CreateMap<MaterialCategory, MaterialCategoryDto>()
            .ForMember(d => d.MaterialType, o => o.MapFrom(s => s.MaterialType.HasValue ? (MaterialType?)s.MaterialType : null));
    }
}
