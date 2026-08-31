namespace NXAI.Product.Application;

using ProductEntity = NXAI.Product.Domain.Aggregates.Product;

public sealed class DependencyRegistrar(IServiceCollection services, IServiceInfo serviceInfo, IConfiguration configuration, ServiceLifetime lifetime = ServiceLifetime.Scoped)
    : AbstractApplicationDependencyRegistrar(services, serviceInfo, configuration, lifetime)
{
    protected override Assembly ApplicationLayerAssembly => Assembly.GetExecutingAssembly();

    protected override Assembly RepositoryOrDomainLayerAssembly => typeof(ProductEntity).Assembly;

    public override void AddApplicationServices()
    {
        AddModuleApplicationServices();
    }
}
