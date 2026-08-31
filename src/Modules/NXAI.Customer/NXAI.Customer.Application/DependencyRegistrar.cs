namespace NXAI.Customer.Application;

using Microsoft.Extensions.DependencyInjection;
using NXAI.Customer.Application.Contracts.Interfaces;
using NXAI.Customer.Application.Contracts.Options;
using NXAI.Customer.Application.HostedServices;
using NXAI.Customer.Application.Services;

public sealed class DependencyRegistrar(IServiceCollection services, IServiceInfo serviceInfo, IConfiguration configuration, ServiceLifetime lifetime = ServiceLifetime.Scoped)
    : AbstractApplicationDependencyRegistrar(services, serviceInfo, configuration, lifetime)
{
    protected override Assembly ApplicationLayerAssembly => Assembly.GetExecutingAssembly();

    protected override Assembly RepositoryOrDomainLayerAssembly => typeof(Domain.Aggregates.RegulationStrategy).Assembly;

    public override void AddApplicationServices()
    {
        AddModuleApplicationServices();
        services.AddScoped<RegulationEntitlementPlatformResolver>();
        services.AddScoped<RegulationEntitlementQuotaValidator>();
        services.AddScoped<ILlmPromptSnapshotResolver>(sp =>
            sp.GetRequiredService<LlmPromptService>());

        var deployment = configuration.GetSection(NXAIDeploymentOptions.SectionName).Get<NXAIDeploymentOptions>()
                         ?? new NXAIDeploymentOptions();
        if (deployment.IsPrivateTenant)
        {
            services.AddHostedService<RegulationPublishOutboxWorker>();
        }
    }
}
