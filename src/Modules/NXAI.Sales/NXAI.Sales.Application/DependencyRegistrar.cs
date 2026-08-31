using NXAI.Sales.Application.Coordination;

namespace NXAI.Sales.Application;

public sealed class DependencyRegistrar(IServiceCollection services, IServiceInfo serviceInfo, IConfiguration configuration, ServiceLifetime lifetime = ServiceLifetime.Scoped)
    : AbstractApplicationDependencyRegistrar(services, serviceInfo, configuration, lifetime)
{
    protected override Assembly ApplicationLayerAssembly => Assembly.GetExecutingAssembly();

    protected override Assembly RepositoryOrDomainLayerAssembly => typeof(SalesOrder).Assembly;

    public override void AddApplicationServices()
    {
        services.AddScoped<SalesReferenceCoordinator>();
        AddModuleApplicationServices();
    }
}
