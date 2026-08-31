using NXAI.AI.Integration.Controllers;
using NXAI.Shared;
using NXAI.Shared.WebApi.Registrar;
using System.Reflection;

namespace NXAI.AI.Integration.Host;

public sealed class DependencyRegistrar(IServiceCollection services, IServiceInfo serviceInfo, IConfiguration configuration)
    : AbstractWebApiDependencyRegistrar(services, serviceInfo, configuration)
{
    public override void AddAdncServices()
    {
        services.AddNXAISharedApplicationInfrastructure(serviceInfo, configuration);

        var redisSection = configuration.GetRequiredSection(NodeConsts.Redis);
        var cachingSection = configuration.GetRequiredSection(NodeConsts.Caching);
        services
            .AddAutoMapper(cfg => { }, typeof(DiagnosisV1Controller).Assembly)
            .AddAdncInfraRedisCaching(typeof(DiagnosisV1Controller).Assembly, redisSection, cachingSection);

        new NXAI.Integration.Application.DependencyRegistrar(services, serviceInfo, configuration).AddApplicationServices();
        AddWebApiDefaultServices();

        var mysqlSection = configuration.GetRequiredSection(NodeConsts.Mysql);
        var rabbitSection = configuration.GetRequiredSection(NodeConsts.RabbitMq);
        services.AddHealthChecks(checksBuilder =>
        {
            checksBuilder
                .AddMySql(mysqlSection)
                .AddRabbitMQ(rabbitSection, serviceInfo.Id);
        });
    }

    protected override IEnumerable<Assembly> GetModuleApiAssemblies() =>
        [typeof(DiagnosisV1Controller).Assembly];
}
