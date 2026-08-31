using AutoMapper;
using NXAI.Customer.Application.Contracts.Dtos;
using NXAI.Customer.Application.Contracts.Enums;
using NXAI.Customer.Domain.Aggregates;

namespace NXAI.Customer.Application;

internal static class EntityMapExtensions
{
    public static void ConfigureEntityMaps(this Profile profile)
    {
        profile.CreateMap<CustomerCreationDto, CustomerProfile>()
            .ForMember(d => d.CustomerType, o => o.MapFrom(s => (int)s.CustomerType))
            .ForMember(d => d.CustomerKind, o => o.MapFrom(s => (int)s.CustomerKind))
            .ForMember(d => d.CustomerStatus, o => o.MapFrom(s => (int)s.CustomerStatus))
            .ForMember(d => d.SourceType, o => o.MapFrom(s => (int)s.SourceType));
        profile.CreateMap<CustomerUpdationDto, CustomerProfile>()
            .ForMember(d => d.CustomerType, o => o.MapFrom(s => (int)s.CustomerType))
            .ForMember(d => d.CustomerKind, o => o.MapFrom(s => (int)s.CustomerKind))
            .ForMember(d => d.CustomerStatus, o => o.MapFrom(s => (int)s.CustomerStatus))
            .ForMember(d => d.SourceType, o => o.MapFrom(s => (int)s.SourceType));
        profile.CreateMap<CustomerProfile, CustomerDto>()
            .ForMember(d => d.CustomerType, o => o.MapFrom(s => (CustomerType)s.CustomerType))
            .ForMember(d => d.CustomerKind, o => o.MapFrom(s => (CustomerKind)s.CustomerKind))
            .ForMember(d => d.CustomerStatus, o => o.MapFrom(s => (CustomerStatus)s.CustomerStatus))
            .ForMember(d => d.SourceType, o => o.MapFrom(s => (CustomerSourceType)s.SourceType));
        profile.CreateMap<CustomerProfile, CustomerOptionDto>()
            .ForMember(d => d.CustomerKind, o => o.MapFrom(s => (CustomerKind)s.CustomerKind));

        profile.CreateMap<CustomerPrivateDeploySaveDto, CustomerPrivateDeploy>();
        profile.CreateMap<CustomerApiKey, CustomerApiKeyDto>()
            .ForMember(d => d.Status, o => o.MapFrom(s => (CustomerApiKeyStatus)s.Status));
        profile.CreateMap<CustomerApiKey, CustomerApiKeyCreatedDto>()
            .ForMember(d => d.Status, o => o.MapFrom(s => (CustomerApiKeyStatus)s.Status));
        profile.CreateMap<CustomerApiCallLog, CustomerApiCallLogDto>();
        profile.CreateMap<CustomerBillingMode, CustomerBillingModeDto>()
            .ForMember(d => d.RuleType, o => o.MapFrom(s => (CustomerBillingRuleType)s.RuleType));
        profile.CreateMap<CustomerBillingAccount, CustomerBillingAccountDto>()
            .ForMember(d => d.CustomerId, o => o.MapFrom(s => s.Id));
        profile.CreateMap<CustomerBalanceTransaction, CustomerBalanceTransactionDto>()
            .ForMember(d => d.TxnType, o => o.MapFrom(s => (CustomerBalanceTxnType)s.TxnType));
    }
}
