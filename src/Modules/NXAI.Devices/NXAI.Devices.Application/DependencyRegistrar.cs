using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using NXAI.Devices.Application.AppServices;
using NXAI.Devices.Application.Middleware;
using NXAI.Devices.Application.Services;
using NXAI.Devices.Application.Subscribers;
using NXAI.Devices.Domain.Aggregates;

namespace NXAI.Devices.Application;

public sealed class DependencyRegistrar(IServiceCollection services, IServiceInfo serviceInfo, IConfiguration configuration, ServiceLifetime lifetime = ServiceLifetime.Scoped)
    : AbstractApplicationDependencyRegistrar(services, serviceInfo, configuration, lifetime)
{
    protected override Assembly ApplicationLayerAssembly => Assembly.GetExecutingAssembly();

    protected override Assembly RepositoryOrDomainLayerAssembly => typeof(Device).Assembly;

    public override void AddApplicationServices()
    {
        services.AddScoped<DeviceContext>();
        services.AddScoped<DeviceSessionStore>();
        services.AddScoped<DeviceActivationSceneTokenizer>();
        AddModuleApplicationServices();

        RegisterCapEventBus();

        services.AddTransient<IStartupFilter, DeviceTokenMiddlewareStartupFilter>();
    }

    private void RegisterCapEventBus() =>
        AddCapEventBus([typeof(DiagnosisResultSubscriber)]);
}
