using AutoMapper;
using NXAI.Devices.Domain.Aggregates;
using NXAI.Shared.Application.Contracts.Dtos;

namespace NXAI.Devices.Application
{
    public sealed class MapperProfile : Profile
    {
        public MapperProfile()
        {
            CreateMap(typeof(PagedModel<>), typeof(PageModelDto<>)).ForMember("XData", opt => opt.Ignore());
            CreateMap<CreatePatientDto, Patient>()
                .ForMember(d => d.DeviceId, opt => opt.Ignore());
            CreateMap<Patient, PatientDto>()
                .ForMember(d => d.PatientId, opt => opt.MapFrom(s => s.Id.ToString()));
        }
    }
}
