using System.Reflection;
using NXAI.Host.API.Infrastructure;
using NXAI.Host.API.Modules;
using NXAI.Shared;
using NXAI.Shared.WebApi.Middleware;
using NXAI.Shared.WebApi.Registrar;
namespace NXAI.Host.API;

/// <summary>
/// 
/// </summary>
/// <param name="services"></param>
/// <param name="serviceInfo"></param>
/// <param name="configuration"></param>
public sealed class DependencyRegistrar(IServiceCollection services, IServiceInfo serviceInfo, IConfiguration configuration)
    : AbstractWebApiDependencyRegistrar(services, serviceInfo, configuration)
{
    public override void AddAdncServices()
    {
        services.AddNXAISharedApplicationInfrastructure(serviceInfo, configuration);
        services.AddNXAIApplicationModules(serviceInfo, configuration, [.. ModuleCatalog.ApplicationRegistrarTypes]);
        services.AddNXAIModuleUnitOfWork();
        services.AddNXAIMessageTrackerServices(configuration);

        AddWebApiDefaultServices();
        services.AddInternalApiKeyAuth(configuration);

        var mysqlSection = configuration.GetRequiredSection(NodeConsts.Mysql);
        var redisSecton = configuration.GetRequiredSection(NodeConsts.Redis);
        var rabbitSecton = configuration.GetRequiredSection(NodeConsts.RabbitMq);
        var clientProvidedName = serviceInfo.Id;
        services.AddHealthChecks(checksBuilder =>
        {
            checksBuilder
                .AddMySql(mysqlSection)
                .AddRedis(redisSecton)
                .AddRabbitMQ(rabbitSecton, clientProvidedName);
        });
    }

    protected override IEnumerable<Assembly> GetModuleApiAssemblies() => ModuleCatalog.ApiAssemblies;
}
