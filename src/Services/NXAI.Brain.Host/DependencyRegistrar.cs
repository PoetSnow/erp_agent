using System.Reflection;
using Microsoft.Extensions.Hosting;
using NXAI.AI.Brain.Controllers;
using NXAI.Brain.Application;
using NXAI.Shared;
using NXAI.Shared.Application.Channels;
using NXAI.Shared.WebApi.Registrar;

namespace NXAI.AI.Brain.Host;

public sealed class DependencyRegistrar(IServiceCollection services, IServiceInfo serviceInfo, IConfiguration configuration)
    : AbstractWebApiDependencyRegistrar(services, serviceInfo, configuration)
{
    public override void AddAdncServices()
    {
        services.AddNXAISharedApplicationInfrastructure(serviceInfo, configuration);
        // Brain 不落操作/登录日志库：去掉共享层注册的写库消费者，避免强依赖 SysLogDb
        RemoveLogConsumersHostedService(services);

        var redisSection = configuration.GetRequiredSection(NodeConsts.Redis);
        var cachingSection = configuration.GetRequiredSection(NodeConsts.Caching);
        services
            .AddAutoMapper(cfg => { }, typeof(BrainConfigController).Assembly)
            .AddAdncInfraRedisCaching(typeof(BrainConfigController).Assembly, redisSection, cachingSection);

        new NXAI.Brain.Application.DependencyRegistrar(services, serviceInfo, configuration).AddApplicationServices();
        AddWebApiDefaultServices();

        var mysqlSection = configuration.GetRequiredSection(NodeConsts.Mysql);
        services.AddHealthChecks(checksBuilder =>
        {
            checksBuilder.AddMySql(mysqlSection);
        });
    }

    protected override IEnumerable<Assembly> GetModuleApiAssemblies() =>
        [typeof(BrainConfigController).Assembly];

    private static void RemoveLogConsumersHostedService(IServiceCollection services)
    {
        var targets = services
            .Where(d => d.ServiceType == typeof(IHostedService)
                        && d.ImplementationType == typeof(LogConsumersHostedService))
            .ToList();
        foreach (var descriptor in targets)
        {
            services.Remove(descriptor);
        }
    }
}
