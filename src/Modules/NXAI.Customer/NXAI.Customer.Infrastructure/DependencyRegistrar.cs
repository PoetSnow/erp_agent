using Microsoft.Extensions.DependencyInjection.Extensions;
using NXAI.Customer.Application.Contracts.Interfaces;
using NXAI.Customer.Application.Contracts.Options;
using NXAI.Customer.Domain.Aggregates;
using NXAI.Customer.Domain.Queries;
using NXAI.Customer.Domain.Repositories;
using NXAI.Customer.Infrastructure.Brain;
using NXAI.Customer.Infrastructure.Deployment;
using NXAI.Customer.Infrastructure.Persistence;
using NXAI.Customer.Infrastructure.Queries;
using NXAI.Customer.Infrastructure.Readers;
using NXAI.Customer.Infrastructure.Repositories;

namespace NXAI.Customer.Infrastructure;

public sealed class DependencyRegistrar(IServiceCollection services, IServiceInfo serviceInfo, IConfiguration configuration, ServiceLifetime lifetime = ServiceLifetime.Scoped)
    : AbstractApplicationDependencyRegistrar(services, serviceInfo, configuration, lifetime)
{
    protected override Assembly ApplicationLayerAssembly => typeof(DependencyRegistrar).Assembly;

    protected override Assembly RepositoryOrDomainLayerAssembly => typeof(EntityInfo).Assembly;

    public override void AddApplicationServices()
    {
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IMedicalDictRepository, MedicalDictRepository>();
        services.AddScoped<IMedicalDictItemRepository, MedicalDictItemRepository>();
        services.AddScoped<IRegulationOutputChannelRepository, RegulationOutputChannelRepository>();
        services.AddScoped<IRegulationEntitlementSkuRepository, RegulationEntitlementSkuRepository>();
        services.AddScoped<IRegulationEntitlementOrderRepository, RegulationEntitlementOrderRepository>();
        services.AddScoped<IRegulationEntitlementGrantRepository, RegulationEntitlementGrantRepository>();
        services.AddScoped<ILlmProfileRepository, LlmProfileRepository>();
        services.AddScoped<ILlmPlatformConfigRepository, LlmPlatformConfigRepository>();
        services.AddScoped<ILlmCustomerBindingRepository, LlmCustomerBindingRepository>();
        services.AddScoped<ILlmPromptRepository, LlmPromptRepository>();
        services.AddScoped<ILlmPromptCustomerBindingRepository, LlmPromptCustomerBindingRepository>();
        services.AddScoped<IRegulationStrategyRepository, RegulationStrategyRepository>();
        services.AddScoped<IRegulationMatchRuleRepository, RegulationMatchRuleRepository>();
        services.AddScoped<IRegulationRuleOutputRepository, RegulationRuleOutputRepository>();
        services.AddScoped<IDiagnosisMatchDimensionRepository, DiagnosisMatchDimensionRepository>();
        services.AddScoped<IDiagnosisMatchDimensionItemRepository, DiagnosisMatchDimensionItemRepository>();

        services.AddScoped<ICustomerQuery, CustomerQuery>();
        services.AddScoped<IMedicalDictQuery, MedicalDictQuery>();
        services.AddScoped<IMedicalDictItemQuery, MedicalDictItemQuery>();
        services.AddScoped<IRegulationOutputChannelQuery, RegulationOutputChannelQuery>();
        services.AddScoped<IRegulationEntitlementSkuQuery, RegulationEntitlementSkuQuery>();
        services.AddScoped<IRegulationEntitlementOrderQuery, RegulationEntitlementOrderQuery>();
        services.AddScoped<IRegulationEntitlementGrantQuery, RegulationEntitlementGrantQuery>();
        services.AddScoped<ILlmProfileQuery, LlmProfileQuery>();
        services.AddScoped<ILlmPromptQuery, LlmPromptQuery>();
        services.AddScoped<IRegulationStrategyQuery, RegulationStrategyQuery>();
        services.AddScoped<IRegulationMatchRuleQuery, RegulationMatchRuleQuery>();
        services.AddScoped<IDiagnosisMatchDimensionQuery, DiagnosisMatchDimensionQuery>();
        services.AddScoped<IDiagnosisMatchDimensionItemQuery, DiagnosisMatchDimensionItemQuery>();

        services.AddScoped<ICustomerReader, CustomerReader>();

        AddModuleMySqlDbContext<CustomerDbContext, EntityInfo>(registerDefaultUnitOfWork: true);
        services.AddNXAIModuleEfBasicRepository<CustomerDbContext, CustomerProfile>(lifetime);
        services.AddNXAIModuleEfBasicRepository<CustomerDbContext, MedicalDict>(lifetime);
        services.AddNXAIModuleEfBasicRepository<CustomerDbContext, MedicalDictItem>(lifetime);
        services.AddNXAIModuleEfBasicRepository<CustomerDbContext, RegulationOutputChannel>(lifetime);
        services.AddNXAIModuleEfBasicRepository<CustomerDbContext, RegulationEntitlementSku>(lifetime);
        services.AddNXAIModuleEfBasicRepository<CustomerDbContext, RegulationEntitlementOrder>(lifetime);
        services.AddNXAIModuleEfBasicRepository<CustomerDbContext, RegulationEntitlementOrderLine>(lifetime);
        services.AddNXAIModuleEfBasicRepository<CustomerDbContext, RegulationEntitlementGrant>(lifetime);
        services.AddNXAIModuleEfBasicRepository<CustomerDbContext, RegulationEntitlementPlatformConfig>(lifetime);
        services.AddNXAIModuleEfBasicRepository<CustomerDbContext, LlmProfile>(lifetime);
        services.AddNXAIModuleEfBasicRepository<CustomerDbContext, LlmPlatformConfig>(lifetime);
        services.AddNXAIModuleEfBasicRepository<CustomerDbContext, LlmCustomerBinding>(lifetime);
        services.AddNXAIModuleEfBasicRepository<CustomerDbContext, LlmPrompt>(lifetime);
        services.AddNXAIModuleEfBasicRepository<CustomerDbContext, LlmPromptCustomerBinding>(lifetime);
        services.AddNXAIModuleEfBasicRepository<CustomerDbContext, RegulationStrategy>(lifetime);
        services.AddNXAIModuleEfBasicRepository<CustomerDbContext, RegulationMatchRule>(lifetime);
        services.AddNXAIModuleEfBasicRepository<CustomerDbContext, RegulationRuleOutput>(lifetime);
        services.AddNXAIModuleEfBasicRepository<CustomerDbContext, DiagnosisMatchDimension>(lifetime);
        services.AddNXAIModuleEfBasicRepository<CustomerDbContext, DiagnosisMatchDimensionItem>(lifetime);
        services.AddNXAIModuleEfBasicRepository<CustomerDbContext, CustomerPrivateDeploy>(lifetime);
        services.AddNXAIModuleEfBasicRepository<CustomerDbContext, CustomerApiKey>(lifetime);
        services.AddNXAIModuleEfBasicRepository<CustomerDbContext, CustomerApiCallLog>(lifetime);
        services.AddNXAIModuleEfBasicRepository<CustomerDbContext, CustomerBillingMode>(lifetime);
        services.AddNXAIModuleEfBasicRepository<CustomerDbContext, CustomerBillingAccount>(lifetime);
        services.AddNXAIModuleEfBasicRepository<CustomerDbContext, CustomerBalanceTransaction>(lifetime);
        services.AddNXAIModuleEfBasicRepository<CustomerDbContext, CustomerAccount>(lifetime);

        RegisterDeploymentServices();
    }

    private void RegisterDeploymentServices()
    {
        services.Configure<NXAIDeploymentOptions>(configuration.GetSection(NXAIDeploymentOptions.SectionName));
        services.Configure<NXAIBrainOptions>(configuration.GetSection(NXAIBrainOptions.SectionName));

        var deployment = configuration.GetSection(NXAIDeploymentOptions.SectionName).Get<NXAIDeploymentOptions>()
                         ?? new NXAIDeploymentOptions();

        if (deployment.IsPrivateTenant)
        {
            services.AddScoped<IRegulationCustomerContext, TenantRegulationCustomerContext>();
            services.AddScoped<ITenantRuntimeContext, TenantRuntimeContext>();
            services.AddScoped<ITenantAlgorithmSnapshotReader, TenantAlgorithmSnapshotReader>();
        }
        else
        {
            services.AddScoped<IRegulationCustomerContext, PlatformRegulationCustomerContext>();
            services.TryAddScoped<ITenantRuntimeContext, NullTenantRuntimeContext>();
        }

        services.AddHttpClient(nameof(BrainRegulationConfigClient));
        services.AddScoped<IBrainRegulationConfigClient, BrainRegulationConfigClient>();
        services.AddScoped<ITenantRegulationPublishOutboxWriter, TenantRegulationPublishOutboxWriter>();
        services.AddScoped<ITenantRuntimeConfigRepository, TenantRuntimeConfigRepository>();
        services.AddScoped<ITenantAlgorithmSnapshotRepository, TenantAlgorithmSnapshotRepository>();
        services.AddScoped<ITenantRegulationPublishOutboxRepository, TenantRegulationPublishOutboxRepository>();
    }
}
